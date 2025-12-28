using My_Shop.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.Entities.Repositories
{
   public interface IProductRepo: IGenericRepo<Product>
    {
        void Update(Product product);

    }
}
