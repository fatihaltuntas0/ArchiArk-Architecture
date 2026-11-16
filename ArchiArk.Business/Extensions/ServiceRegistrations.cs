using ArchiArk.Business.Services.AboutUsServices;
using ArchiArk.Business.Services.ContactMessageServices;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ArchiArk.Business.Extensions
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddServicesExt(this IServiceCollection services)
        {
            services.Scan(options =>
                options
                .FromAssemblyOf<BusinessAssembly>()
                .AddClasses(x => x.Where(t => t.Name.EndsWith("Service")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );

            // Stop at the first failing rule of each property, so one field gives one message (not NotEmpty + format).
            ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        } 
    }
}
