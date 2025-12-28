using My_Shop.Entities.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop.Entities.ViewModels
{
    public class ShoppingCart
    {
        public Product? Product { get; set; }

        [Range(1, 20, ErrorMessage = "Please enter a value greater than or equal to 1")]
        public int Count { get; set; }

    }
}
