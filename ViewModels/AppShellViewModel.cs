using SignInWorkout.Views;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class AppShellViewModel : ViewModelBase
    {
        private readonly SignInPage _signInPage;

        // מאפיינים דינמיים ל-Header
        public string UserName => (App.Current as App)?.CurrentUser?.FirstName ?? "Guest";
        public string UserRole => IsAdmin ? "Admin" : "Regular User";
        public bool IsAdmin => (App.Current as App)?.CurrentUser?.IsAdmin ?? false;

        public ICommand GoToHomeCommand { get; }
        public ICommand GoToAccountCommand { get; }
        public ICommand GoToAdminCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand GoToInstagramCommand { get; }

        public AppShellViewModel(SignInPage signInPage)
        {
            _signInPage = signInPage;

            GoToHomeCommand = new Command(async () => {
                await Shell.Current.GoToAsync("//MainPage");
                Shell.Current.FlyoutIsPresented = false;
            });

            GoToAccountCommand = new Command(async () => {
                await Shell.Current.GoToAsync("//UserDetailsPage");
                Shell.Current.FlyoutIsPresented = false;
            });

            GoToAdminCommand = new Command(async () => {
                await Shell.Current.GoToAsync("//AdminPage");
                Shell.Current.FlyoutIsPresented = false;
            });

            GoToInstagramCommand = new Command(async () => {
                await Launcher.OpenAsync("https://www.instagram.com/shahareiz2?igsh=M2Q3aW80dmFrbXJ0");
            });

            LogoutCommand = new Command(Logout);
        }

        public void NotifyIsAdminChanged()
        {
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(UserRole));
        }

        private void Logout()
        {
            (App.Current as App)!.CurrentUser = null;
            NotifyIsAdminChanged();
            Shell.Current.FlyoutIsPresented = false;
            Application.Current!.Windows[0].Page = new NavigationPage(_signInPage);
        }
    }
}