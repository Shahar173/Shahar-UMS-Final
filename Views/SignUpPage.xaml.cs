using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage(SignUpViewModel vm)
    {
        InitializeComponent();
        // Wire the "Go back to SignIn" command
        vm.NavigateToSignInCommand = new Command(async () => await Navigation.PopAsync());
        BindingContext = vm;
    }
}
