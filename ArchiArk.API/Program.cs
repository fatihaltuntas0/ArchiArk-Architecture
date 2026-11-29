using ArchiArk.API.Security;
using ArchiArk.Business.Extensions;
using ArchiArk.Business.Seed;
using ArchiArk.DataAccess.Extensions;
using Microsoft.AspNetCore.Authorization;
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

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
await app.Services.SeedAdminAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
