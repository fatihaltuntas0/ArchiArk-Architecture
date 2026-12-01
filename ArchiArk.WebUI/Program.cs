using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Filters;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpClientServices(builder.Configuration);

builder.Services.AddServiceRegistrationsExt(builder.Configuration);

builder.Services.AddHttpContextAccessor();

// Behind the reverse proxy (Caddy) the app sees plain HTTP from the proxy: trust X-Forwarded-For/Proto so redirects and cookies
// use https. Caddy keeps the original Host header, so X-Forwarded-Host is deliberately not trusted (AllowedHosts does not check it). Known networks/proxies are cleared on purpose: only the proxy can reach the container.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// In a container the auth cookie and antiforgery keys must survive restarts: keep the Data Protection keys on a mounted volume.
// Not configured in local development (the default per-user key ring is used).
var keysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(keysPath))
{
    builder.Services.AddDataProtection()
        .SetApplicationName("ArchiArk.WebUI")
        .PersistKeysToFileSystem(new DirectoryInfo(keysPath));
}

builder.Services.AddAuthentication(AuthSchemes.Smart)
    .AddPolicyScheme(AuthSchemes.Smart, null, options =>
    {
        options.ForwardDefaultSelector = context => AuthSchemes.ForPath(context.Request.Path);
    })
    // Admin panel session: only accounts with panel access can get this cookie
    .AddCookie(AuthSchemes.Admin, options =>
    {
        options.LoginPath = "/Admin/Auth/Login";
        options.LogoutPath = "/Admin/Auth/Logout";
        options.AccessDeniedPath = "/Admin/Error/403";
        // The cookie must not outlive the JWT it carries; an expired JWT gives a 401 from the API instead
        options.SlidingExpiration = false;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = "ArchiArkAdmin";
    })
    // Public site session (visitors). The login pages below are built with the site; the paths are reserved here.
    .AddCookie(AuthSchemes.Site, options =>
    {
        options.LoginPath = "/Hesap/Giris";
        options.LogoutPath = "/Hesap/Cikis";
        options.AccessDeniedPath = "/Hesap/Giris";
        options.SlidingExpiration = false;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = "ArchiArkSite";
    });

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.Filters.Add<ValidationExceptionFilter>();
    // The antiforgery token is validated on every POST (the form tag helper generates the token automatically)
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Secure by default: every action needs a logged-in user (AuthorizeFilter) with the permission its controller/action maps to
    // (PermissionAuthorizationFilter) unless it is marked [AllowAnonymous]
    options.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build()));
    options.Filters.Add<PermissionAuthorizationFilter>();
});

var app = builder.Build();

// Must run first so every later middleware sees the original scheme and host
app.UseForwardedHeaders();

// The admin panel and the visitor account pages must never appear in search results (header covers every page under them)
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    if (path.StartsWithSegments("/Admin", StringComparison.OrdinalIgnoreCase) || path.StartsWithSegments("/hesap", StringComparison.OrdinalIgnoreCase))
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Error/500");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// TLS and the 80 -> 443 redirect belong to the reverse proxy in production
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
// Body-less responses such as 400/404 are re-executed to the template's error page
app.UseStatusCodePagesWithReExecute("/Admin/Error/{0}");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
