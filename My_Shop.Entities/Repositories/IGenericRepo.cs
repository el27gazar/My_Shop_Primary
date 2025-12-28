using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.Entities.Repositories
// Generic Repository Interface عام للكل الكلاسات
{
    public interface IGenericRepo<T> where T : class
    {
        //_Context.Categories.Include("Product").ToList();
        //_Context.Categories.where(c => c.Name.Contains("Elect")).ToList();
        // لو عايز يرجع داتا معينة بناء علي شرط معين
      public IEnumerable<T> GetAll(Expression<Func<T,bool>>? exp=null ,string? IncWord=null);

        // لو عايز يرجع داتا بسيرش معين مش شرط ب بالايدي
       public T GetByexp(Expression<Func<T, bool>>? exp=null, string? IncWord= null);
       public void Add(T entity);
    
      public  void Delete(T entity);

        
    }
}
