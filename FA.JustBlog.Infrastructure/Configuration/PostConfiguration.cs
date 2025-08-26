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
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(Post));
            builder.HasKey(x => x.Id);

            builder.Property(p => p.CreateBy).HasDefaultValue(1);
            builder.Property(p => p.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(p => p.UpdateBy).HasDefaultValue(1);
            builder.Property(p => p.UpdateDate).HasDefaultValue(fixedDate);
            builder.Property(p => p.IsDeleted).HasDefaultValue(false);
        }
    }
}
