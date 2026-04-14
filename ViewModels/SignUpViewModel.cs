using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignInWorkout.Helper;
using SignInWorkout.Models;
using SignInWorkout.Service;
using System;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class SignUpViewModel : ViewModelBase
    {
        #region Fields
        private readonly IDBService _db;
        private string? _firstName;
        private string? _lastName;
        private string? _userEmail;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword = true;
        private string? _passwordIconCode;
        private string? _errorMessage;
        private bool _errorVisible;
        #endregion

        #region Properties
        public string? FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsSignUpButtonEnabled)); }
        }
        public string? LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsSignUpButtonEnabled)); }
        }
        public string? UserEmail
        {
            get => _userEmail;
            set { _userEmail = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsSignUpButtonEnabled)); }
        }
        public string? UserPassword
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsSignUpButtonEnabled)); }
        }
        public string? UserMobile
        {
            get => _mobile;
            set { _mobile = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsSignUpButtonEnabled)); }
        }
        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set { _entryAsPassword = value; OnPropertyChanged(); }
        }
        public string? PasswordIconCode
        {
            get => _passwordIconCode;
            set { _passwordIconCode = value; OnPropertyChanged(); }
        }
        public string? ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }
        public bool ErrorVisible
        {
            get => _errorVisible;
            set { _errorVisible = value; OnPropertyChanged(); }
        }

        /// <summary>Button is enabled only when ALL fields are non-empty.</summary>
        public bool IsSignUpButtonEnabled =>
            !string.IsNullOrWhiteSpace(FirstName) &&
            !string.IsNullOrWhiteSpace(LastName) &&
            !string.IsNullOrWhiteSpace(UserEmail) &&
            !string.IsNullOrWhiteSpace(UserPassword) &&
            !string.IsNullOrWhiteSpace(UserMobile);
        #endregion

        #region Commands
        public ICommand ShowPasswordCommand { get; }
        public ICommand SignUpCommand { get; }
        public ICommand NavigateToSignInCommand { get; set; }   // set from code-behind
        #endregion

        public SignUpViewModel(IDBService db)
        {
            _db = db;
            _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePassword);
            SignUpCommand = new Command(async () => await OnSignUp());
            // NavigateToSignInCommand is wired from SignUpPage code-behind
            NavigateToSignInCommand = new Command(() => { });
        }

        private void TogglePassword()
        {
            EntryAsPassword = !EntryAsPassword;
            PasswordIconCode = EntryAsPassword ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;
        }

        private async System.Threading.Tasks.Task OnSignUp()
        {
            ErrorVisible = false;

            // Validate fields
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(UserEmail) || string.IsNullOrWhiteSpace(UserPassword) ||
                string.IsNullOrWhiteSpace(UserMobile))
            {
                ErrorMessage = "Please fill in all fields.";
                ErrorVisible = true;
                return;
            }

            // Check if email already registered
            if (_db.EmailExists(UserEmail!))
            {
                ErrorMessage = "This email is already registered.";
                ErrorVisible = true;
                return;
            }

            // Create new user
            var newUser = new User
            {
                FirstName = FirstName!,
                LastName = LastName!,
                UserEmail = UserEmail!,
                UserPassword = UserPassword!,
                UserMobile = UserMobile!,
                RegDate = DateTime.Now
            };
            _db.AddUser(newUser);

            // Set as current user and navigate to Shell
            (App.Current as App)!.CurrentUser = newUser;
            var shell = IPlatformApplication.Current!.Services.GetService<AppShell>();
            Application.Current!.Windows[0].Page = shell;
        }
    }
}
