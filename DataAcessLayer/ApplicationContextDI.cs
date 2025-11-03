using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcessLayer
{
    public static class ApplicationContextDI
    {
        public static IServiceCollection AddApplicationContextDI(this IServiceCollection services)
        {
            return services;
        }
    }
}
