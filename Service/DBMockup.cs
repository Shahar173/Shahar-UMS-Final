using SignInWorkout.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SignInWorkout.Service
{
    public interface IDBService
    {
        List<User> Users { get; }
        bool IsExist(string uEmail, string uPass);
        bool EmailExists(string uEmail);
        void AddUser(User user);
        User GetUserByEmail(string uEmail);
        void RemoveUser(User user);
        void UpdateUser(User user);
    }

    public class DBMockup : IDBService
    {
        private List<User> _users = new List<User>();
        public List<User> Users { get { return _users; } }

        public DBMockup()
        {
            _users = new List<User>
            {
                new User { Id = 1, FirstName = "Shahar", LastName = "Eizenberg", UserEmail = "eizshahar@gmail.com", UserPassword = "admin", UserMobile = "0547528249", IsAdmin = true, RegDate = DateTime.Now.AddDays(-30)},
                new User { Id = 2, FirstName = "Panda", LastName = "Po", UserEmail = "user1@mail.com", UserPassword = "pass1", UserMobile = "0503965294", IsAdmin = false, RegDate = DateTime.Now.AddDays(-20) },
                new User { Id = 3, FirstName = "Master", LastName = "Shifu", UserEmail = "user1@mail.com", UserPassword = "pass2", UserMobile = "0516925893", IsAdmin = false, RegDate = DateTime.Now.AddDays(-10) },
            
            };
        }

        public bool IsExist(string uEmail, string uPass)
            => _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);

        public bool EmailExists(string uEmail)
            => _users.Any(u => u.UserEmail == uEmail);

        public User GetUserByEmail(string uEmail)
            => _users.FirstOrDefault(u => u.UserEmail == uEmail)!;

        public void AddUser(User user)
        {
            if (user != null)
            {
                user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
                user.RegDate = DateTime.Now;
                _users.Add(user);
            }
        }

        public void RemoveUser(User user)
        {
            if (user != null)
                _users.Remove(user);
        }

        public void UpdateUser(User user)
        {
            if (user == null) return;
            var index = _users.FindIndex(u => u.Id == user.Id);
            if (index >= 0)
                _users[index] = user;
        }
    }
}
