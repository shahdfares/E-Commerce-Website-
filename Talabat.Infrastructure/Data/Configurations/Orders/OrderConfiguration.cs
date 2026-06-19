using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.OrderAggregate;

namespace Talabat.Infrastructure.Data.Configurations.Orders
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsOne(O => O.ShippingAddress, shippingAddress => shippingAddress.WithOwner());
           
            builder.Property(O => O.Status)
                .HasConversion(

                                  OStatus => OStatus.ToString(),
                                  OStatus => (OrderStatus) Enum.Parse(typeof(OrderStatus), OStatus)
                );

            builder.HasOne(O => O.DeliveryMethod)
              .WithMany()
              .OnDelete(DeleteBehavior.SetNull);

            builder.Property(O => O.SubTotal).HasColumnType("decimal(12,2)");

        }
    }
}
