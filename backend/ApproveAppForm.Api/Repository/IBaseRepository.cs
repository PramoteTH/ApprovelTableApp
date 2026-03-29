namespace ApproveAppForm.Repository;

public interface IBaseRepository<T> where T : class
{
    List<T> GetAll();
    List<T> GetByIds(List<int> ids);
    T Create(T entity);
    T? Update(int id, T entity);
    List<T> UpdateAll(List<T> entities);
}
