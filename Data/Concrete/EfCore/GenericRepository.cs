using Data.Abstract;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Concrete.EfCore
{
    public class GenericRepository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        protected readonly DbContext context;
        public GenericRepository(DbContext _context) => context = _context;
        public TEntity GetById(int id)
        {
            return context.Set<TEntity>().Find(id);
        }
        public List<TEntity> GetAll()
        {
            return context.Set<TEntity>().ToList();
        }

        public void Create(TEntity entity)
        {
            context.Set<TEntity>().Add(entity);
        }
        public virtual void Update(TEntity entity)
        {
            context.Entry(entity).State = EntityState.Modified;
        }
        public void Delete(TEntity entity)
        {
            context.Set<TEntity>().Remove(entity);
        }
    }
}
