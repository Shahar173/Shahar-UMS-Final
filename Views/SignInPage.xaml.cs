using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage(SignInViewModel vm)
    {
        InitializeComponent();
        vm.Navigation = this.Navigation;
        BindingContext = vm;
    }
}
