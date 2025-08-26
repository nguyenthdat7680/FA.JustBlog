using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FA.JustBlog.Infrastructure.Context
{
    public class JustBlogDbContext : DbContext
    {
        public JustBlogDbContext(DbContextOptions<JustBlogDbContext> options) : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PostTag> PostTags { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Rate> Rates { get; set; }
        public DbSet<ImageFile> ImageFiles { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Post>()
        .HasQueryFilter(p => !p.IsDeleted); // Lọc bỏ các bài viết đã bị xóa mềm
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new PostConfiguration());
            modelBuilder.ApplyConfiguration(new TagConfiguration());
            modelBuilder.ApplyConfiguration(new PostTagConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new RateConfiguration());
            modelBuilder.ApplyConfiguration(new ImageFileConfiguration());

            // Seed Data
            var fixedDate = DateTime.Now;

            // Seed Roles
            var roleAdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
            var roleUserId = Guid.Parse("00000000-0000-0000-0000-000000000002");
            

            // Seed Users
            var adminUserId = Guid.NewGuid();
            var normalUserId = Guid.NewGuid();
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = adminUserId,
                    UserName = "admin",
                    Password = "Admin@123", // Mật khẩu chỉ là demo
                    DisplayName = "Admin User",
                    Email = "admin@example.com",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    RoleId = roleAdminId
                  
                },
                new User
                {
                    Id = normalUserId,
                    UserName = "user",
                    Password = "User@123",
                    DisplayName = "Normal User",
                    Email = "user@example.com",
                    DateOfBirth = new DateTime(1995, 5, 5),
               
                }
            );

            // Seed Categories
            var categoryTechId = Guid.NewGuid();
            var categoryProgrammingId = Guid.NewGuid();
            var categoryWebDevId = Guid.NewGuid();
            var categoryAIId = Guid.NewGuid();
            var categoryDatabaseId = Guid.NewGuid();

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = categoryTechId,
                    Name = "Technology",
                    Description = "All about the latest technology trends."
                },
                new Category
                {
                    Id = categoryProgrammingId,
                    Name = "Programming",
                    Description = "Guides, tutorials, and best practices for software development."
                },
                new Category
                {
                    Id = categoryWebDevId,
                    Name = "Web Development",
                    Description = "Everything you need to know about front-end and back-end web development."
                },
                new Category
                {
                    Id = categoryAIId,
                    Name = "Artificial Intelligence",
                    Description = "Exploring AI, Machine Learning, and Data Science."
                },
                new Category
                {
                    Id = categoryDatabaseId,
                    Name = "Database Management",
                    Description = "Tips and techniques for working with SQL and NoSQL databases."
                }
            );


            // Seed Posts
            var post1Id = Guid.NewGuid();
            var post2Id = Guid.NewGuid();
            var post3Id = Guid.NewGuid();
            var post4Id = Guid.NewGuid();
            var post5Id = Guid.NewGuid();

            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = post1Id,
                    Title = "Welcome to JustBlog",
                    Content = "This is the first post on JustBlog. Stay tuned for more amazing content!",
                    PostedOn = fixedDate,
                    AuthorId = adminUserId,
                    ViewCount = 120,
                    Published = true,
                    CategoryId = categoryTechId,
                    UserId = adminUserId
                },
                new Post
                {
                    Id = post2Id,
                    Title = "The Future of AI in Software Development",
                    Content = "Artificial Intelligence is transforming the way we develop software. Let's explore the latest trends and predictions.",
                    PostedOn = fixedDate.AddDays(-5),
                    AuthorId = adminUserId,
                    ViewCount = 250,
                    Published = true,
                    CategoryId = categoryTechId,
                    UserId = adminUserId
                },
                new Post
                {
                    Id = post3Id,
                    Title = "10 Tips to Improve Your C# Skills",
                    Content = "If you're looking to enhance your C# programming skills, here are 10 essential tips to follow.",
                    PostedOn = fixedDate.AddDays(-10),
                    AuthorId = adminUserId,
                    ViewCount = 380,
                    Published = true,
                    CategoryId = categoryProgrammingId,
                    UserId = adminUserId
                },
                new Post
                {
                    Id = post4Id,
                    Title = "How to Build a REST API with ASP.NET Core",
                    Content = "In this guide, we will build a REST API from scratch using ASP.NET Core and best practices.",
                    PostedOn = fixedDate.AddDays(-15),
                    AuthorId = adminUserId,
                    ViewCount = 540,
                    Published = true,
                    CategoryId = categoryAIId,
                    UserId = adminUserId
                },
                new Post
                {
                    Id = post5Id,
                    Title = "Top 5 Web Development Trends in 2025",
                    Content = "Web development is evolving fast. Here are the top 5 trends that will shape the industry in 2025.",
                    PostedOn = fixedDate.AddDays(-20),
                    AuthorId = adminUserId,
                    ViewCount = 720,
                    Published = true,
                    CategoryId = categoryDatabaseId,
                    UserId = adminUserId
                }
            );

            // Seed Tags
            var tagCSharpId = Guid.NewGuid();
            modelBuilder.Entity<Tag>().HasData(
                new Tag
                {
                    Id = tagCSharpId,
                    Name = "C#",
                    Description = "Posts related to C# programming language"
                }
            );

            // Seed PostTags
            modelBuilder.Entity<PostTag>().HasData(
                new PostTag
                {
                    PostId = post1Id,
                    TagId = tagCSharpId
                }
            );

            // Seed Comments
            modelBuilder.Entity<Comment>().HasData(
                new Comment
                {
                    Id = Guid.NewGuid(),
                    Content = "This is a great post!",
                    CommentTime = fixedDate,
                    PostId = post1Id,
                    UserId = normalUserId
                }
            );

            // Seed Rates
            modelBuilder.Entity<Rate>().HasData(
                new Rate
                {
                    UserId = normalUserId,
                    PostId = post1Id,
                    Score = 5,
                    CreatedDate = fixedDate
                }
            );
        }

    }
}
