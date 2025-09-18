using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface ParentRepo
    {

        public List<Parent>  GetParents();

        public void DeleteParent(int id);

        public Parent findByIdParent(int id);

        public void UpdateParent(Parent u);


    }
}
