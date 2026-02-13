using RealProject.Models;

namespace RealProject.Services;

public interface IBaseService<T> where T : BaseEntity
{
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
    T GetById(int id);
    List<T> GetAll();
}
