using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FA.JustBlog.Infrastructure.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(Category));
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

            builder.Property(c => c.CreateBy).HasDefaultValue(1);
            builder.Property(c => c.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(c => c.UpdateBy).HasDefaultValue(1);
            builder.Property(c => c.UpdateDate).HasDefaultValue(fixedDate);
        }
    }
}
