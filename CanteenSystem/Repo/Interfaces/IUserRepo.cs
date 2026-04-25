using CanteenSystem.Models;

namespace CanteenSystem.Repo.Interfaces
{
    public interface IUserRepo:IGenericRepo<User>
    {
       public List<User> Filter(int? id);

        public List<User> Search(string? name);
    }
}
