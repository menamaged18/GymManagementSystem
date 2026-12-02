using System.Linq.Expressions;
using GymManagementSystem.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly GymDbContext _context;
    private readonly DbSet<T> _set;

    public Repository(GymDbContext context) { _context = context; _set = context.Set<T>(); }
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public async Task<IReadOnlyList<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync();
    public IQueryable<T> Query() => _set;
    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _set.AsNoTracking().Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
}
