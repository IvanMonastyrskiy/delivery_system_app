using DeliverySystemApp.Data;
using DeliverySystemApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;

namespace DeliverySystemApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            var connectionString = "Host=localhost;Port=5432;Database=food_delivery_db;Username=postgres;Password=20Ivan062005";
            
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            builder.Services.AddScoped<ClientService>();
            builder.Services.AddScoped<RegistrationService>();
            builder.Services.AddScoped<LoginService>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddSingleton<UserSessionService>();
            builder.Services.AddScoped<WarehouseService>();
            builder.Services.AddScoped<WarehouseLogService>();
            builder.Services.AddScoped<EmployeeManagementService>();
            builder.Services.AddScoped<ReportService>();
            builder.Services.AddScoped<WarehouseReportService>();
            builder.Services.AddScoped<WarehouseLogReportService>();
            builder.Services.AddScoped<ClientReportService>();
            builder.Services.AddScoped<OrderReportService>();




            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });
            
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
