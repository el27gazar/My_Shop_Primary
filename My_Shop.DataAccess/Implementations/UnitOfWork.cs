using My_Shop.DataAccess.Data;
using My_Shop.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.DataAccess.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
      
        public UnitOfWork(AppDbContext context) 
        {
            _context = context;
           Categories = new CategoryRepo(context);
        }
        public ICategoryRepo Categories { get; private set; }
        public IProductRepo Products => new ProductRepo(_context);

        public void Dispose()
        {
           _context.Dispose();
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

    
    }
}
