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
    public class PostTagConfiguration : IEntityTypeConfiguration<PostTag>
    {
        public void Configure(EntityTypeBuilder<PostTag> builder)
        {
            builder.ToTable(nameof(PostTag));

            builder.HasKey(x => new { x.PostId, x.TagId });

            builder.HasOne(x => x.Post)
                   .WithMany(x => x.PostTags)
                   .HasForeignKey(x => x.PostId);

            builder.HasOne(x => x.Tag)
                   .WithMany(x => x.PostTags)
                   .HasForeignKey(x => x.TagId);


        }
    }
}
