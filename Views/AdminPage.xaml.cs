using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage(AdminPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
