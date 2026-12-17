using AcademicApp.Services;
using AcademicApp.Shared.Services;
using Microsoft.Extensions.Logging;
using System;

namespace AcademicApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont(
                        "OpenSans-Regular.ttf",
                        "OpenSansRegular");
                });

            // Device-specific services
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // GPS / Geolocation Service
            builder.Services.AddSingleton<ILocationService, LocationService>();

            builder.Services.AddSingleton<OfflineDatabase>();
            builder.Services.AddSingleton<IOfflineDatabase>(
                sp => sp.GetRequiredService<OfflineDatabase>());

            // Blazor WebView
            builder.Services.AddMauiBlazorWebView();

            // HTTP Client untuk mengakses AcademicApi
            builder.Services.AddScoped(sp =>
            {
                var handler = new HttpClientHandler();

#if DEBUG
                // Untuk sertifikat HTTPS lokal saat pengembangan
                handler.ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
#endif

                return new HttpClient(handler)
                {
                    BaseAddress = new Uri("https://10.0.2.2:7186/")
                };
            });

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
