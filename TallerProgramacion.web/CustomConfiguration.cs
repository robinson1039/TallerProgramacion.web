using AspNetCoreHero.ToastNotification;
using Microsoft.EntityFrameworkCore;
using TallerProgramacion.web.Core;
using TallerProgramacion.web.Data;
using TallerProgramacion.web.Services.Abstractions;
using TallerProgramacion.web.Services.Implementations;

namespace TallerProgramacion.web
{
    public static class CustomConfiguration
    {
        public static WebApplicationBuilder AddCustomConfiguration(this WebApplicationBuilder builder)
        {
            // 1. Cargar el archivo .env ANTES de acceder a la configuración
            DotNetEnv.Env.Load();

            // 2. Leer la variable desde el archivo .env
            var envConnection = Environment.GetEnvironmentVariable("MY_DB_CONNECTION");

            // 3. Si existe en el .env, sobrescribir lo que está en appsettings.json
            if (!string.IsNullOrWhiteSpace(envConnection))
            {
                builder.Configuration["ConnectionStrings:MyConnection"] = envConnection;
            }

            // 4. Leer la cadena de conexión final
            var cnn = builder.Configuration.GetConnectionString("MyConnection");

            if (string.IsNullOrWhiteSpace(cnn))
                throw new Exception("❌ No se encontró ConnectionStrings:MyConnection ni en appsettings.json ni en .env");

            Console.WriteLine($"🔌 Usando conexión: {cnn}");

            // 5. Registrar DbContext con la conexión correcta
            builder.Services.AddDbContext<DataContext>(options =>
            {
                options.UseSqlServer(cnn);
            });

            // 6. AutoMapper
            builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));

            builder.Services.AddNotyf(config =>
            {
                config.DurationInSeconds = 10;
                config.IsDismissable = true;
                config.Position = NotyfPosition.BottomRight;
            });
            // 6. Registrar servicios personalizados
            AddServices(builder);

            // 7. Para acceder al usuario, claims, request, etc.
            builder.Services.AddHttpContextAccessor();

            return builder;
        }

        private static void AddServices(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<ITaskList, TaskListService>();
            builder.Services.AddScoped<ITipCalculator, TipCalculator>();
            builder.Services.AddScoped<IPasswordGenerator, PasswordGenerator>();
            builder.Services.AddSingleton<IGastoService, GastoService>();
            builder.Services.AddSingleton<IReservaService, ReservaService>();
            builder.Services.AddSingleton<INoteService, NoteService>();
            builder.Services.AddSingleton<IEventService, EventService>();
            builder.Services.AddSingleton<IRecipeService, RecipeService>();
            builder.Services.AddScoped<IMemoryGameService, MemoryGameService>();
            builder.Services.AddSingleton<ISurveyService, SurveyService>();
            builder.Services.AddScoped<ICronometroService, CronometroService>();
        }
    }
}

// Ensure your project references the NuGet package:
// AutoMapper.Extensions.Microsoft.DependencyInjection
// You can install it via NuGet Package Manager or with:
// dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
