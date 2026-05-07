using HOMEWORK3.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HOMEWORK3
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            IServiceCollection services = new ServiceCollection();

            services.AddTransient<EmailService>();
            services.AddTransient<SmsService>();
            services.AddTransient<PushNotificationService>();

            services.AddSingleton<UiLogger>();

            services.AddSingleton<MainForm>();

            var serviceProvider = services.BuildServiceProvider();
            Application.Run(serviceProvider.GetRequiredService<MainForm>());
        }
    }
}