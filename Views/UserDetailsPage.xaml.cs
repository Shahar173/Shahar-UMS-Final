using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class UserDetailsPage : ContentPage
{
    private readonly UserDetailsPageViewModel _viewModel;

    public UserDetailsPage(UserDetailsPageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}
