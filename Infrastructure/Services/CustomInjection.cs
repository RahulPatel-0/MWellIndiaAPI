using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public static class CustomInjection
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services)
        {

            return services;
        }
    }
}
