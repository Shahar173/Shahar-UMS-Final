using SignInWorkout.Models;
using SignInWorkout.Service;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class UserDetailsPageViewModel : ViewModelBase, IQueryAttributable
    {
        #region Fields
        private readonly IDBService _db;
        private User? _selectedUser;
        private string? _firstName;
        private string? _lastName;
        private string? _email;
        private string? _mobile;
        private bool _isDeleteVisible;
        #endregion

        #region Properties
        public string? FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }
        public string? LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }
        public string? Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }
        public string? Mobile
        {
            get => _mobile;
            set { _mobile = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Delete button is visible only for Admin users.
        /// A non-Admin user cannot delete themselves or anyone.
        /// </summary>
        public bool IsDeleteVisible
        {
            get => _isDeleteVisible;
            set { _isDeleteVisible = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public Command UpdateCommand { get; }
        public Command DeleteCommand { get; }
        #endregion

        public UserDetailsPageViewModel(IDBService db)
        {
            _db = db;
            UpdateCommand = new Command(OnUpdate);
            DeleteCommand = new Command(OnDelete);
        }

        /// <summary>
        /// Called by Shell navigation when parameters are passed.
        /// If no "selectedUser" param → load the currently logged-in user.
        /// </summary>
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            User? user = null;

            if (query.TryGetValue("selectedUser", out var obj) && obj is User u)
                user = u;
            else
                user = (App.Current as App)?.CurrentUser;

            if (user == null) return;

            _selectedUser = user;
            FirstName = user.FirstName;
            LastName  = user.LastName;
            Email     = user.UserEmail;
            Mobile    = user.UserMobile;

            // Only Admin users can see (and use) the Delete button
            var currentUser = (App.Current as App)?.CurrentUser;
            IsDeleteVisible = currentUser?.IsAdmin == true;
        }

        private async void OnUpdate()
        {
            if (_selectedUser == null) return;

            _selectedUser.FirstName  = FirstName;
            _selectedUser.LastName   = LastName;
            _selectedUser.UserMobile = Mobile;
            _db.UpdateUser(_selectedUser);

            await Application.Current!.MainPage!.DisplayAlert(
                "Success", "User updated successfully.", "OK");

            await Shell.Current.GoToAsync("..");
        }

        private async void OnDelete()
        {
            if (_selectedUser == null) return;

            bool confirmed = await Application.Current!.MainPage!.DisplayAlert(
                "Delete User",
                $"Are you sure you want to delete {_selectedUser.FirstName} {_selectedUser.LastName}?",
                "Yes", "No");

            if (!confirmed) return;

            _db.RemoveUser(_selectedUser);

            await Application.Current!.MainPage!.DisplayAlert(
                "Deleted", "User deleted successfully.", "OK");

            // Go back to users list (or main page if came from account button)
            await Shell.Current.GoToAsync("..");
        }
    }
}
