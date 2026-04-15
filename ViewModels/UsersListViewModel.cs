using SignInWorkout.Models;
using SignInWorkout.Service;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class UsersListViewModel : ViewModelBase
    {
        private readonly IDBService _db;
        private string? _searchText;

        public string? SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); OnSearch(); }
        }

        public ObservableCollection<User> AllUsers { get; set; } = new();
        public ICommand SearchCommand { get; }
        public ICommand ClearFilterCommand { get; }
        public ICommand GetAllUsersCommand { get; }
        public ICommand UserDetailsPageCommand { get; }
        public UsersListViewModel(IDBService db)
        {
            _db = db;
            SearchCommand = new Command(OnSearch);
            GetAllUsersCommand = new Command(LoadAllUsers);
            ClearFilterCommand = new Command(ClearFilter);
            UserDetailsPageCommand = new Command<User>(GoToAccountPage);
            LoadAllUsers();
        }

        public void LoadAllUsers()
        {
            var usersFromDb = _db.Users.ToList();
            AllUsers.Clear();
            foreach (var user in usersFromDb) AllUsers.Add(user);
        }

        private void OnSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) { LoadAllUsers(); return; }

            var filtered = _db.Users.Where(u =>
                (u.FirstName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                (u.LastName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                (u.UserEmail?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true)
            ).ToList();

            AllUsers.Clear();
            foreach (var user in filtered) AllUsers.Add(user);
        }

        private void ClearFilter() { SearchText = string.Empty; LoadAllUsers(); }

        private async void GoToAccountPage(User user)
        {
            if (user == null) return;
            var param = new Dictionary<string, object> { { "selectedUser", user } };
            await Shell.Current.GoToAsync("UserDetailsPage", param);
        }
    }
}