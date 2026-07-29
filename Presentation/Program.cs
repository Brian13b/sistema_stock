using Microsoft.Extensions.DependencyInjection;
using Presentation;
using SistemaStock.Api.Services;
using SistemaStock.Domain.Interfaces;
using SistemaStock.Infrastructure.Data;
using SistemaStock.Infrastructure.Repositories;
using System;
using System.Windows.Forms;

namespace SistemaStock.Presentation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            ConfigureServices(services);

            using var serviceProvider = services.BuildServiceProvider();

            var mainForm = serviceProvider.GetRequiredService<FrmPrincipal>();

            Application.Run(mainForm);
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            services.AddSingleton<SqliteConnectionFactory>();

            services.AddTransient<IProductoRepository, ProductoRepository>();
            services.AddTransient<IClienteRepository, ClienteRepository>();
            services.AddTransient<IVentaRepository, VentaRepository>();
            services.AddTransient<IPagoRepository, PagoRepository>();

            services.AddTransient<ProductoService>();
            services.AddTransient<VentaService>();
            services.AddTransient<CuentaCorrienteService>();

            services.AddTransient<FrmPrincipal>();
            services.AddTransient<FrmPuntoVenta>();
            services.AddTransient<FrmStock>();
            services.AddTransient<FrmVentas>();
            services.AddTransient<FrmClientes>();
            services.AddTransient<FrmCaja>();
        }
    }
}