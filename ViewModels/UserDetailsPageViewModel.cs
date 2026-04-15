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

        public bool IsDeleteVisible
        {
            get => _isDeleteVisible;
            set { _isDeleteVisible = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        #endregion

        public UserDetailsPageViewModel(IDBService db)
        {
            _db = db;
            UpdateCommand = new Command(OnUpdate);
            DeleteCommand = new Command(OnDelete);

            // טעינה ראשונית
            LoadCurrentUser();
        }

        private void LoadCurrentUser()
        {
            var currentUser = (App.Current as App)?.CurrentUser;
            if (currentUser != null)
            {
                SetUserData(currentUser);
                // זמנית למטרות בדיקה, ניתן להחליף ל-currentUser.IsAdmin
                IsDeleteVisible = true;
            }
        }

        private void SetUserData(User user)
        {
            _selectedUser = user;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.UserEmail;
            Mobile = user.UserMobile;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("selectedUser", out var obj) && obj is User u)
            {
                SetUserData(u);

                var currentUser = (App.Current as App)?.CurrentUser;
                IsDeleteVisible = currentUser?.IsAdmin == true;
            }
        }

        private async void OnUpdate()
        {
            if (_selectedUser == null) return;

            _selectedUser.FirstName = FirstName;
            _selectedUser.LastName = LastName;
            _selectedUser.UserMobile = Mobile;

            _db.UpdateUser(_selectedUser);

            // שימוש ב-Shell.Current כדי למנוע אזהרות Null
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlert("Success", "Details updated successfully.", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }

        private async void OnDelete()
        {
            if (_selectedUser == null) return;

            if (Shell.Current == null) return;

            // שימוש ב-Shell.Current מונע את האזהרה של Application.Current.MainPage
            bool confirmed = await Shell.Current.DisplayAlert(
                "Delete User",
                $"Are you sure you want to delete {FirstName}?",
                "Yes", "No");

            if (!confirmed) return;

            // ביצוע המחיקה
            _db.RemoveUser(_selectedUser);

            await Shell.Current.DisplayAlert("Deleted", "User deleted successfully.", "OK");

            // ניווט מוחלט חזרה לרשימה כדי לרענן את ה-Stack
            await Shell.Current.GoToAsync("//UsersListPage");
        }
    }
}