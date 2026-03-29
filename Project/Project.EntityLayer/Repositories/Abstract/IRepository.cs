using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Repositories.Abstract
{
    public interface IRepository<T> where T : class
    {
        // Okuma
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Yazma
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        // Kaydetme
        Task<int> SaveChangesAsync();
    }
}
