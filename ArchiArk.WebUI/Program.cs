using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Filters;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpClientServices(builder.Configuration);

builder.Services.AddServiceRegistrationsExt(builder.Configuration);

builder.Services.AddHttpContextAccessor();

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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Error/500");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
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
