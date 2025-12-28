using Microsoft.EntityFrameworkCore;
using My_Shop.DataAccess.Data;
using My_Shop.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.DataAccess.Implementations
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepo(AppDbContext context)
        {
            _context = context;
            //اختصاص جدول معين من قاعدة البيانات (اختصار)
            _dbSet = _context.Set<T>();
        }
        public void Add(T entity)
        {
           _dbSet.Add(entity);

        }

        public void Delete(T entity)
        {
            _dbSet?.Remove(entity);
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? exp=null, string? IncWord=null)
        {
           IQueryable<T> query = _dbSet;
            if (exp != null)
            {
                query = query.Where(exp);
            }
            if (!string.IsNullOrEmpty(IncWord))
            {
                var includes = IncWord.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return query.ToList();
        }

        public T GetByexp(Expression<Func<T, bool>>? exp=null, string? IncWord=null)
        {
            IQueryable<T> query = _dbSet;
            if (exp != null)
            {
                query = query.Where(exp);
            }
            if (!string.IsNullOrEmpty(IncWord))
            {
                var includes = IncWord.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var include in includes)
                {
                    query = query.Include(include.Trim());
                }
            }
            return query.SingleOrDefault();
        }
    }
}
