namespace CanteenSystem.Repo.Interfaces
{
    public interface IGenericRepo<T>
    {
        List<T> GetAll();
        T GetById(int id);
        void Delete(T item);
        void Update(T item);
        void Add(T item);
        void Save();        
    }
}
