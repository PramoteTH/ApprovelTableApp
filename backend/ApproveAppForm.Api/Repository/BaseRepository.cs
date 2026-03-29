using ApproveAppForm.Data;
using ApproveAppForm.Models;
using Microsoft.EntityFrameworkCore;

namespace ApproveAppForm.Repository;

public abstract class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected BaseRepository(AppDbContext db)
    {
        _context = db;
        _dbSet = db.Set<T>();
    }

    public List<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public List<T> GetByIds(List<int> ids)
    {
        return _dbSet.Where(a => ids.Contains(a.id)).ToList();
    }

    public T Create(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
        return entity;
    }

    public T? Update(int id, T entity)
    {
        T? existing = _dbSet.Find(id);
        if (existing is null) return null;

        _context.Entry(existing).CurrentValues.SetValues(entity);
        _context.SaveChanges();
        return existing;
    }

    public List<T> UpdateAll(List<T> entities)
    {
        List<int> ids = entities.Select(e => e.id).ToList();
        List<T> existingList = _dbSet.Where(a => ids.Contains(a.id)).ToList();

        foreach (T existing in existingList)
        {
            T updated = entities.First(e => e.id == existing.id);
            _context.Entry(existing).CurrentValues.SetValues(updated);
        }

        _context.SaveChanges();
        return existingList;
    }
}
