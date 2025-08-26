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
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(Tag));
            builder.HasKey(t => t.Id);

            builder.Property(t => t.CreateBy).HasDefaultValue(1);
            builder.Property(t => t.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(t => t.UpdateBy).HasDefaultValue(1);
            builder.Property(t => t.UpdateDate).HasDefaultValue(fixedDate);

        }

       
    }
}
