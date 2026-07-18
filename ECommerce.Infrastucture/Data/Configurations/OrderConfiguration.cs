using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastucture.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(O => O.Items)
                   .WithOne();

            builder.Property(O => O.SubTotal).HasColumnType("decimal(8,2)");

            builder.OwnsOne(O => O.ShipToAddress, address =>
            {
                address.Property(X => X.FirstName).HasMaxLength(50);
                address.Property(X => X.LastName).HasMaxLength(50);
                address.Property(X => X.City).HasMaxLength(50);
                address.Property(X => X.Street).HasMaxLength(50);
                address.Property(X => X.Country).HasMaxLength(50);
            });
            builder.Property(X => X.Status).HasConversion<string>().HasMaxLength(50);
        }
    }
}
