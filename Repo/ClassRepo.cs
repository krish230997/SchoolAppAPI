using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;

namespace SchoolManagementSystem.Repo
{
    public interface ClassRepo
    {
        public string AddClass(Class c);

        public List<Class> getClass();

        public void DeleteClass(int id);

        public Class findById(int id);

        public void UpdateClass(Class c);

    }
}
