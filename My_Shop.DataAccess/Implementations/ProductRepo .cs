
using My_Shop.DataAccess.Data;
using My_Shop.Entities.Models;
using My_Shop.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.DataAccess.Implementations
{
    public class ProductRepo : GenericRepo<Product>, IProductRepo
    {
        public void Update(Product product)
        {
           var existingproduct = _context.Products.Find(product.Id);
            if (existingproduct != null)
            {
                existingproduct.Name = product.Name;
                existingproduct.Description = product.Description;
                existingproduct.Price = product.Price;
                existingproduct.imgUrl = product.imgUrl;
                existingproduct.CategoryId = product.CategoryId;

            }
        }

        private readonly AppDbContext _context;
        public ProductRepo(AppDbContext context): base(context)
        {
                _context = context;
        }
    }
}
