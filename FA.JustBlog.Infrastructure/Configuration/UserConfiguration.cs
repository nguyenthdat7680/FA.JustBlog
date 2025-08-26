using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FA.JustBlog.Infrastructure.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(User));
            builder.HasKey(u => u.Id);

            builder.Property(u => u.UserName).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Password).IsRequired().HasMaxLength(255);

            builder.HasOne(u => u.Role)
                   .WithMany(r => r.Users)
                   .HasForeignKey(u => u.RoleId);

            builder.Property(u => u.CreateBy).HasDefaultValue(1);
            builder.Property(u => u.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(u => u.UpdateBy).HasDefaultValue(1);
            builder.Property(u => u.UpdateDate).HasDefaultValue(fixedDate);

            // Định nghĩa ID cố định cho User Role
            var roleUserId = Guid.Parse("00000000-0000-0000-0000-000000000002");

            // Set RoleId mặc định nếu không chỉ định
            builder.Property(u => u.RoleId)
                   .HasDefaultValue(roleUserId);
        }

        
    }
}
