using App_Pos_System.Components.Layout.NavMenu;
using App_Pos_System.Components.Pages.PosPage.ScanPage;
using App_Pos_System.Services.Data;
using App_Pos_System.Services.Interface;
using App_Pos_System.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            services.AddTransient<BaseViewModel>();
            services.AddSingleton<NavMenuViewModel>();
            services.AddTransient<ScanPageViewModel>();
            return services;
        }

        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            return services;
        }

        public static IServiceCollection AddViewPage(this IServiceCollection services)
        {
            services.AddTransient<ScanPage>();
            return services;
        }
    }
}
