using SignInWorkout.Models;
using SignInWorkout.Service;
using System.Collections.ObjectModel;
using System.Linq;

namespace SignInWorkout.ViewModels
{
    public class UsersListViewModel : ViewModelBase
    {
        #region Fields
        private readonly IDBService _db;
        private List<User> _allUsersCache = new();
        private string? _searchText;
        #endregion

        #region Properties
        public string? SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ClearFilterCommand?.ChangeCanExecute();
            }
        }

        public ObservableCollection<User> AllUsers { get; set; } = new();
        #endregion

        #region Commands
        public Command? SearchCommand { get; }
        public Command? ClearFilterCommand { get; }
        public Command? GetAllUsersCommand { get; }
        public Command<User>? UserDetailsPageCommand { get; }
        #endregion

        public UsersListViewModel(IDBService db)
        {
            _db = db;
            SearchCommand       = new Command(OnSearch);
            GetAllUsersCommand  = new Command(LoadAllUsers);
            ClearFilterCommand  = new Command(ClearFilter, () => !string.IsNullOrEmpty(SearchText));
            UserDetailsPageCommand = new Command<User>(GoToAccountPage);
        }

        private void LoadAllUsers()
        {
            _allUsersCache = _db.Users.ToList();
            AllUsers.Clear();
            foreach (var user in _allUsersCache)
                AllUsers.Add(user);
        }

        private void ClearFilter()
        {
            SearchText = string.Empty;
            LoadAllUsers();
        }

        private void OnSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadAllUsers();
                return;
            }

            var filtered = _allUsersCache.Where(u =>
                (u.FirstName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                (u.LastName?.Contains(SearchText,  StringComparison.OrdinalIgnoreCase) == true) ||
                (u.UserEmail?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true)
            ).ToList();

            AllUsers.Clear();
            foreach (var user in filtered)
                AllUsers.Add(user);
        }

        private async void GoToAccountPage(User user)
        {
            if (user == null) return;
            var param = new Dictionary<string, object> { { "selectedUser", user } };
            await Shell.Current.GoToAsync("///UserDetailsPage", param);
        }
    }
}
