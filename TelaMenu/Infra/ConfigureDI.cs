using AssistenciaDomain;
using AssistenciaRepository.Base;
using AssistenciaRepository.Context;
using AssistenciaService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace AssistenciaApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceProvider? ServiceProvider { get; private set; }

        public static void ConfigureServices()
        {
            var services = new ServiceCollection();

            var caminhoConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "ConfigDB.txt");
            var connectionString = File.Exists(caminhoConfig)
                ? File.ReadAllText(caminhoConfig).Trim()
                : "Server=localhost\\SQLEXPRESS;Database=AssistenciaTecnicaDB;Trusted_Connection=True;TrustServerCertificate=True;";

            services.AddDbContext<MyDBContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));

            // Registre aqui os formulários de cadastro conforme for criando
            services.AddTransient<Cadastros.CadastroCliente>();
            services.AddTransient<FormPrincipal>();

            ServiceProvider = services.BuildServiceProvider();
        }
    }
}