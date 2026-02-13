using RealProject.Context;
using RealProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace RealProject.Repositories;

public class GenericRepository<T> : IGenericRepository<T>
    where T : BaseEntity
{
    protected readonly BombaDbContext _context;

    public GenericRepository(BombaDbContext context)
    {
        _context = context;
    }

    public void Create(T entity)
    {
        _context.Set<T>().Add(entity);
        entity.CreatedDate = DateTime.Now;
    }

    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
        entity.UpdatedDate = DateTime.Now;
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
        entity.DeletedDate = DateTime.Now;
    }

    public T GetById(int id)
    {
        return _context.Set<T>().Find(id);
    }

    public List<T> GetAll()
    {
        return _context.Set<T>().ToList();
    }
}
