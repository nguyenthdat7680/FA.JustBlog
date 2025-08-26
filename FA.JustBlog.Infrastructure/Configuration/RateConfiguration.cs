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
    public class RateConfiguration : IEntityTypeConfiguration<Rate>
    {
        public void Configure(EntityTypeBuilder<Rate> builder)
        {
            builder.ToTable(nameof(Rate));
            builder.HasKey(r => new { r.UserId, r.PostId }); // Composite Key

            builder.HasOne(r => r.User)
                .WithMany(u => u.Rates) // Thêm navigation property trong User
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction); // Không xóa dữ liệu liên quan

            builder.HasOne(r => r.Post)
                .WithMany(p => p.Rates) // Thêm navigation property trong Post
                .HasForeignKey(r => r.PostId)
                .OnDelete(DeleteBehavior.Cascade); // Giữ CASCADE nếu cần
        }
    }
}
