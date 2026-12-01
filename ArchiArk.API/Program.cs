using ArchiArk.API.Security;
using ArchiArk.Business.Extensions;
using ArchiArk.Business.Seed;
using ArchiArk.DataAccess.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Authorization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRepositoriesExt(builder.Configuration)
                .AddServicesExt(builder.Configuration);

builder.Services.AddControllers(option =>
{
    option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    option.Filters.Add(new AuthorizeFilter());
    option.Filters.Add<PermissionAuthorizationFilter>();
});

// TEMPORARY: disables authorization while the admin panel is being developed (Development only).
// To turn it off, set "DisableAuthorization": false in appsettings.Development.json.
if (builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("DisableAuthorization"))
{
    builder.Services.AddSingleton<IAuthorizationHandler, DevAllowAllAuthorizationHandler>();
}

// Behind the reverse proxy (Caddy) the app sees plain HTTP from the proxy: trust X-Forwarded-For/Proto so redirects and cookies
// use https. Caddy keeps the original Host header, so X-Forwarded-Host is deliberately not trusted (AllowedHosts does not check it). Known networks/proxies are cleared on purpose: only the proxy can reach the container.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Must run first so every later middleware sees the original scheme and host
app.UseForwardedHeaders();

await app.Services.SeedAdminAsync();
await app.Services.SeedDemoAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

// TLS and the 80 -> 443 redirect belong to the reverse proxy in production; the WebUI calls the API over plain HTTP
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
