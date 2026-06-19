using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entity.OrderAggregate
{
    public class OrderItems : BaseEntity
    {
        public OrderItems(ProductItemOrdered product, decimal price, int quantity)
        {
            Product = product;
            Price = price;
            Quantity = quantity;
        }
        public OrderItems()
        {
            
        }

        public ProductItemOrdered Product { get; set; }    // Navigational Property [ONE to ONE [Total] From Both Sides]
        public decimal Price { get; set; }
        public int Quantity { get; set; }

    }
}
