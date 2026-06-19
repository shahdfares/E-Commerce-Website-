using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entity.OrderAggregate
{
    public class Order :BaseEntity
    {
        public Order(string buyerEmail, Address shippingAddress, DeliveryMethod? deliveryMethod, ICollection<OrderItems> items, decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            SubTotal = subTotal;
        }
        public Order()
        {
            
        }

        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public Address ShippingAddress { get; set; }                          // Navigational property [ONE to ONE From Both Sides]
        
        //  public int DeliveryMethodId { get; set; }                                       // Foriegn Key  [At Configuration]
        public DeliveryMethod? DeliveryMethod { get; set; }                                // Navigational Property [ONE]
        public ICollection<OrderItems> Items { get; set; } = new HashSet<OrderItems>();    // Navigational Property [MANY]
        public decimal SubTotal { get; set; }                                              // (Quantity * Price ) [WithoutCost]
        
        //Driven Attribute
        public decimal GetTotal()
                      => SubTotal + DeliveryMethod.Cost;                                     // (Quantity * Price ) [WithoutCost]
        public string PaymentIntentId { get; set; } = string.Empty;

    } 
}
