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
    internal class OrderItemsConfiguration : IEntityTypeConfiguration<OrderItems>
    {
        public void Configure(EntityTypeBuilder<OrderItems> builder)
        {

            builder.Property(O => O.Price).HasColumnType("decimal(12,2)");

            builder.OwnsOne(O => O.Product, product => product.WithOwner());      

        }
    }
}
