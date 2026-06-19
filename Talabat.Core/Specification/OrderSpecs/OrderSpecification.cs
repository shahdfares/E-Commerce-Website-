using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.OrderAggregate;

namespace Talabat.Core.Specification.OrderSpecs
{
    public class OrderSpecification : BaseSpecification<Order>
    {
        public OrderSpecification(string buyerEmail)
            :base(O => O.BuyerEmail == buyerEmail)
        {
            ApplyIncludeforOrder();

            AddOrderByDesc(O => O.OrderDate);
        }


        public OrderSpecification( int orderId , string buyerEmail)
            :base(O => O.BuyerEmail == buyerEmail && O.Id == orderId)
        {
            ApplyIncludeforOrder();
        }

        private void ApplyIncludeforOrder()
        {
            Include.Add(O => O.DeliveryMethod);
            Include.Add(O => O.Items);
        }
    }
}
