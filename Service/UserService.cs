using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;
using SchoolApi.Repo;
using SchoolApi.Data;

namespace SchoolApi.Service
{

    public class UserService : UserRepo
    {
        private readonly ApplicationDbContext db;
        public UserService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public string addUser(User u)
        {

            var existinguser = db.Users.FirstOrDefault(x => x.Email.Equals(u.Email));
            if (existinguser != null)
            {
                return "Already Present";
            }
            else

            {
                u.status = "Active";

                if (u.Role == "Parent")
                {
                    Parent p = new Parent()
                    {
                        Name = u.FullName,
                        Email = u.Email,
                        PhoneNumber = u.Phone,
                        status = u.status
                    };
                    db.Parents.Add(p);
                    db.SaveChanges();
                }
                db.Users.Add(u);
                db.SaveChanges();
                return "Added Succesfully";
            }
        }

        public List<User> getUsers()
        {
            var data = db.Users.Where(x => x.status.Equals("Active")).ToList();
            return data;
        }

        public void DeleteUser(int id)
        {
            var Userid = db.Users.Find(id);
            Userid.status = "InActive";
            db.Users.Update(Userid);
            db.SaveChanges();

        }

        public User findById(int id)
        {
            var data = db.Users.Find(id);

            return data;
        }

        public void UpdateUser(User u)
        {
            db.Users.Update(u);
            db.SaveChanges();
        }

    }
}
