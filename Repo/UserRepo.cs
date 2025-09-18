using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface UserRepo
    {

        public  string addUser(User u);

        public List<User> getUsers();

        public void DeleteUser(int id);

        public User findById(int id);

        public void UpdateUser(User u);


    }
}
