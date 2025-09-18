using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolManagementSystem.Repo;
using SchoolApi.Data;

namespace SchoolApi.Service
{
    public class ClassService : ClassRepo
    {
        private readonly ApplicationDbContext db;

        public ClassService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public string AddClass(Class c)
        {
            var existingClass = db.Classes.FirstOrDefault(x => x.ClassName.Equals(c.ClassName) && x.Section.Equals(c.Section));
            if (existingClass != null)
            {
                return "Data Is Alreday Present";
            }
            else
            {
                c.status = "Active";
                db.Classes.Add(c);
                db.SaveChanges();
                return "Added Succesfully";

            }
        }

        public  void DeleteClass(int id)
        {
            var data = findById(id);
            data.status = "InActive";
            db.Classes.Update(data);
            db.SaveChanges();
        }

        public Class findById(int id)
        {
            var data = db.Classes.Find(id);
            return data;
        }

         public  List<Class>getClass()
         {
            var data = db.Classes.Where(x=>x.status!="InActive").ToList();
            return data;
         }

         public  void UpdateClass(Class c)
         {
            db.Classes.Update(c);
            db.SaveChanges();
         }
    }
}
