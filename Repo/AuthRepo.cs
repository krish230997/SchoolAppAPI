using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface AuthRepo
    {
        public User Login(string email, string password);
    }
}
