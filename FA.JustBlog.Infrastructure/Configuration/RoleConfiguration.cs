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
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            var fixedDate = new DateTime(2024, 1, 1);

            builder.ToTable(nameof(Role));
            builder.HasKey(x => x.Id);

            builder.Property(r => r.CreateBy).HasDefaultValue(1);
            builder.Property(r => r.CreateDate).HasDefaultValue(fixedDate);
            builder.Property(r => r.UpdateBy).HasDefaultValue(1);
            builder.Property(r => r.UpdateDate).HasDefaultValue(fixedDate);

            // Định nghĩa ID cố định cho Roles
            var roleAdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
            var roleUserId = Guid.Parse("00000000-0000-0000-0000-000000000002");

            // Seed Roles
            builder.HasData(
                new Role { Id = roleAdminId, Name = "Admin", Description = "Administrator role" },
                new Role { Id = roleUserId, Name = "User", Description = "Regular user role" }
            );
        }
    }
}
