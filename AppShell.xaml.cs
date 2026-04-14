using SignInWorkout.ViewModels;

namespace SignInWorkout;

public partial class AppShell : Shell
{
    public AppShell(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // Register routes for Shell navigation
        Routing.RegisterRoute(nameof(Views.UserDetailsPage), typeof(Views.UserDetailsPage));
    }
}
