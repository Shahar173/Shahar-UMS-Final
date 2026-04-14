using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SignInWorkout.Service;
using SignInWorkout.ViewModels;
using SignInWorkout.Views;

namespace SignInWorkout
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf",     "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf",    "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf","MaterialIcons");
                });

            // ── Services (Singleton: one instance for the entire app lifetime) ──────
            builder.Services.AddSingleton<IDBService, DBMockup>();

            // ── Shell (Singleton: only one shell) ────────────────────────────────────
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<AppShellViewModel>();

            // ── Pages (Transient: fresh instance on every navigation) ─────────────────
            builder.Services.AddTransient<SignInPage>();
            builder.Services.AddTransient<SignUpPage>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<UsersListPage>();
            builder.Services.AddTransient<UserDetailsPage>();

            // MainPage is registered as Singleton so the Shell can reuse it
            builder.Services.AddSingleton<MainPage>();

            // ── ViewModels ────────────────────────────────────────────────────────────
            builder.Services.AddTransient<SignInViewModel>();
            builder.Services.AddTransient<SignUpViewModel>();
            builder.Services.AddTransient<AdminPageViewModel>();
            builder.Services.AddTransient<UsersListViewModel>();
            builder.Services.AddTransient<UserDetailsPageViewModel>();
            builder.Services.AddSingleton<MainPageViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}
