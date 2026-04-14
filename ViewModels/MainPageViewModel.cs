using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        private string _welcomeText = string.Empty;

        public string WelcomeText
        {
            get => _welcomeText;
            set { _welcomeText = value; OnPropertyChanged(); }
        }

        public ICommand GoToAccountCommand { get; }

        public MainPageViewModel()
        {
            var user = (App.Current as App)?.CurrentUser;
            WelcomeText = user != null
                ? $"Hello {user.FirstName} {user.LastName}"
                : "Welcome!";

            GoToAccountCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//UserDetailsPage"));
        }
    }
}
