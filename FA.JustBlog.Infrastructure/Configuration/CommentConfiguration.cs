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
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            //builder.ToTable(nameof(Comment));

            //builder.HasKey(c => c.Id);

            //builder.Property(c => c.Content)
            //       .IsRequired();

            //builder.Property(c => c.CommentTime)
            //       .IsRequired();

            //builder.HasOne(c => c.Post)
            //       .WithMany(p => p.Comments)
            //       .HasForeignKey(c => c.PostId)
            //       .OnDelete(DeleteBehavior.Cascade); // Khi xóa Post, xóa luôn Comment.

            //builder.HasOne(c => c.User)
            //       .WithMany(u => u.Comments)
            //       .HasForeignKey(c => c.UserId)
            //       .OnDelete(DeleteBehavior.NoAction); // Khi xóa User, giữ lại Comment.

            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(Comment));
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Content).IsRequired();
            builder.Property(c => c.CommentTime).IsRequired();

            builder.HasOne(c => c.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.User)
                   .WithMany(u => u.Comments)
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Property(c => c.CreateBy).HasDefaultValue(1);
            builder.Property(c => c.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(c => c.UpdateBy).HasDefaultValue(1);
            builder.Property(c => c.UpdateDate).HasDefaultValue(fixedDate);
        }
    }
}
