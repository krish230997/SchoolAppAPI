using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolManagementSystem.Repo;
using SchoolApi.Data;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class AuthService : AuthRepo
    {
        private readonly ApplicationDbContext db;

        public AuthService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public User Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
    }
}
