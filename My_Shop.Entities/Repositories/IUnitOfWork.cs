using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.Entities.Repositories
{
    public interface IUnitOfWork:IDisposable
    {
        // بسجل اي ريبو عندي هنا لكل كلاس ريبوزيتوري 
        ICategoryRepo Categories { get; }
        IProductRepo Products { get; }
        int Save();
    }
}
