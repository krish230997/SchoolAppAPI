using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;
using SchoolApi.Repo;
using SchoolApi.Data;

namespace SchoolApi.Service
{
    public class ParentService :ParentRepo
    {
        private readonly ApplicationDbContext db;
        public ParentService( ApplicationDbContext db) 
        { 
            this.db = db;
        }

       public void DeleteParent(int id)
        {
            var exsitingParent=findByIdParent(id);
            if (exsitingParent != null)
            {
                exsitingParent.status = "InActive";
                db.Parents.Update(exsitingParent);
                db.SaveChanges();
            }

        }

       public Parent findByIdParent(int id)
        {
            var data = db.Parents.Find(id);
            return data;
        }

       public List<Parent> GetParents()
        {
            var data = db.Parents.Where(x => x.status.Equals("Active")).ToList();
            return data;
        }

      public void UpdateParent(Parent p)
        {
            db.Parents.Update(p);
            db.SaveChanges();
        }
    }
}
