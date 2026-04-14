using SignInWorkout.Models;
using System;
using System.Collections.Generic;

namespace SignInWorkout.Service
{
    /// <summary>
    /// SQLite implementation placeholder - not used in this version.
    /// Switch in MauiProgram.cs by replacing DBMockup with DBSQLiteService.
    /// </summary>
    public class DBSQLiteService : IDBService
    {
        public List<User> Users => throw new NotImplementedException();
        public bool IsExist(string uEmail, string uPass) => throw new NotImplementedException();
        public bool EmailExists(string uEmail) => throw new NotImplementedException();
        public User GetUserByEmail(string uEmail) => throw new NotImplementedException();
        public void AddUser(User user) => throw new NotImplementedException();
        public void RemoveUser(User user) => throw new NotImplementedException();
        public void UpdateUser(User user) => throw new NotImplementedException();
    }
}
