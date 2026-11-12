using ArchiArk.Business.Services.AboutUsServices;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchiArk.Business.Extensions
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddServicesExt(this IServiceCollection services)
        {
            services.AddScoped<IAboutUsServices, AboutUsServices>();

            return services;
        } 
    }
}
