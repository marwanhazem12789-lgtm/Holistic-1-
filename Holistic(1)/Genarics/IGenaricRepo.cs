namespace Holistic_1_.Genarics
{
    public interface IGenaricRepo<T> where T : class
    {
        Task<T> GetById(int id);
        Task<List<T>> GetAll();
        void Delete(T entity);
        void Update(T entity);
        Task Add(T entity);
    }
}
