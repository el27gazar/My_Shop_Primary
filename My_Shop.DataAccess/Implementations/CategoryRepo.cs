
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
    public class CategoryRepo : GenericRepo<Category>, ICategoryRepo
    {
        public void Update(Category category)
        {
           var existingCategory = _context.Categories.Find(category.Id);
            if (existingCategory != null)
            {
                existingCategory.Name = category.Name;
                existingCategory.Description = category.Description;
                existingCategory.CreatedTime = category.CreatedTime;

            }
        }

        private readonly AppDbContext _context;
        public CategoryRepo(AppDbContext context): base(context)
        {
                _context = context;
        }
    }
}
