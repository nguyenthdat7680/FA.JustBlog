using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FA.JustBlog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class datnt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40011b40-5a23-4318-ad31-3a2974918906"));

            migrationBuilder.DeleteData(
                table: "Comment",
                keyColumn: "Id",
                keyValue: new Guid("27b01fba-413c-4395-9084-9e450330ba54"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5c4ff33e-709d-43ee-92de-4c8d9519c39e"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("71e42297-f526-47a8-9c02-78ad34630683"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("b572f7c4-4370-4f21-8c2e-a914cd15ffb7"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("f3560c96-2ded-4a03-842d-fd9d4b7e96ea"));

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostId", "TagId" },
                keyValues: new object[] { new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("dd35132a-c9e9-4442-a63e-45207f9d8d0f") });

            migrationBuilder.DeleteData(
                table: "Rate",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("7bcf7a91-a9cb-4032-99a5-17c8a73aadb6") });

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("545183e8-9aad-482d-9dbb-1b917617df7a"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a711ae42-d38a-4e29-b9c5-6862a5a42296"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d06095a4-85b5-4eb0-970a-9e01f5fd6798"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"));

            migrationBuilder.DeleteData(
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("dd35132a-c9e9-4442-a63e-45207f9d8d0f"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("7bcf7a91-a9cb-4032-99a5-17c8a73aadb6"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("2f9bf8eb-ff1b-4daa-a000-c8af1fbecdbf"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"));

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("3d2f9750-2809-4b73-b20c-33ead56f055b"), "All about the latest technology trends.", "Technology" },
                    { new Guid("455373bf-cf83-42a0-b7f5-ffe7e55c0d54"), "Everything you need to know about front-end and back-end web development.", "Web Development" },
                    { new Guid("7611c939-6704-4190-b235-48da680b9897"), "Tips and techniques for working with SQL and NoSQL databases.", "Database Management" },
                    { new Guid("b0fd284e-c7da-497f-bf4a-cc7470db94d8"), "Exploring AI, Machine Learning, and Data Science.", "Artificial Intelligence" },
                    { new Guid("da04f568-c23e-432b-b4ff-4d897106e126"), "Guides, tutorials, and best practices for software development.", "Programming" }
                });

            migrationBuilder.InsertData(
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("8fd467dd-1ab4-45fe-965f-e8a5c820066e"), "Posts related to C# programming language", "C#" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "RoleId", "Status", "UserName" },
                values: new object[] { new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), "", "", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin User", "admin@example.com", "Admin@123", "", new Guid("00000000-0000-0000-0000-000000000001"), false, "admin" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "Status", "UserName" },
                values: new object[] { new Guid("95de9ed1-b8f6-4433-82f9-fd6fcfcdaae5"), "", "", new DateTime(1995, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Normal User", "user@example.com", "User@123", "", false, "user" });

            migrationBuilder.InsertData(
                table: "Post",
                columns: new[] { "Id", "AuthorId", "CategoryId", "Content", "PostedOn", "Published", "Title", "UserId", "ViewCount" },
                values: new object[,]
                {
                    { new Guid("097a3fbc-73ac-474c-9242-69231f5df3b4"), new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), new Guid("b0fd284e-c7da-497f-bf4a-cc7470db94d8"), "In this guide, we will build a REST API from scratch using ASP.NET Core and best practices.", new DateTime(2025, 3, 14, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), true, "How to Build a REST API with ASP.NET Core", new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), 540 },
                    { new Guid("5b87c447-ae32-4ca7-a94c-01c7de6c7dfc"), new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), new Guid("da04f568-c23e-432b-b4ff-4d897106e126"), "If you're looking to enhance your C# programming skills, here are 10 essential tips to follow.", new DateTime(2025, 3, 19, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), true, "10 Tips to Improve Your C# Skills", new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), 380 },
                    { new Guid("601af22a-a58b-4943-8a87-3a01c21f23f1"), new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), new Guid("7611c939-6704-4190-b235-48da680b9897"), "Web development is evolving fast. Here are the top 5 trends that will shape the industry in 2025.", new DateTime(2025, 3, 9, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), true, "Top 5 Web Development Trends in 2025", new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), 720 },
                    { new Guid("871221fd-fa39-4691-baad-a70e75e8a3f4"), new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), new Guid("3d2f9750-2809-4b73-b20c-33ead56f055b"), "Artificial Intelligence is transforming the way we develop software. Let's explore the latest trends and predictions.", new DateTime(2025, 3, 24, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), true, "The Future of AI in Software Development", new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), 250 },
                    { new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), new Guid("3d2f9750-2809-4b73-b20c-33ead56f055b"), "This is the first post on JustBlog. Stay tuned for more amazing content!", new DateTime(2025, 3, 29, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), true, "Welcome to JustBlog", new Guid("131e273b-a304-4352-87cc-0880c4c49c81"), 120 }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "CommentTime", "Content", "IsDeleted", "PostId", "UserId" },
                values: new object[] { new Guid("d0e9ee3d-a25d-4ddd-8a91-750d8845c24a"), new DateTime(2025, 3, 29, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), "This is a great post!", false, new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("95de9ed1-b8f6-4433-82f9-fd6fcfcdaae5") });

            migrationBuilder.InsertData(
                table: "PostTag",
                columns: new[] { "PostId", "TagId" },
                values: new object[] { new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("8fd467dd-1ab4-45fe-965f-e8a5c820066e") });

            migrationBuilder.InsertData(
                table: "Rate",
                columns: new[] { "PostId", "UserId", "CreatedDate", "Score" },
                values: new object[] { new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("95de9ed1-b8f6-4433-82f9-fd6fcfcdaae5"), new DateTime(2025, 3, 29, 17, 23, 53, 340, DateTimeKind.Local).AddTicks(5669), 5 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("455373bf-cf83-42a0-b7f5-ffe7e55c0d54"));

            migrationBuilder.DeleteData(
                table: "Comment",
                keyColumn: "Id",
                keyValue: new Guid("d0e9ee3d-a25d-4ddd-8a91-750d8845c24a"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("097a3fbc-73ac-474c-9242-69231f5df3b4"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5b87c447-ae32-4ca7-a94c-01c7de6c7dfc"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("601af22a-a58b-4943-8a87-3a01c21f23f1"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("871221fd-fa39-4691-baad-a70e75e8a3f4"));

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostId", "TagId" },
                keyValues: new object[] { new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("8fd467dd-1ab4-45fe-965f-e8a5c820066e") });

            migrationBuilder.DeleteData(
                table: "Rate",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"), new Guid("95de9ed1-b8f6-4433-82f9-fd6fcfcdaae5") });

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("7611c939-6704-4190-b235-48da680b9897"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0fd284e-c7da-497f-bf4a-cc7470db94d8"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("da04f568-c23e-432b-b4ff-4d897106e126"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("da93c3aa-9534-4349-9653-5a973f9cfdd8"));

            migrationBuilder.DeleteData(
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("8fd467dd-1ab4-45fe-965f-e8a5c820066e"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("95de9ed1-b8f6-4433-82f9-fd6fcfcdaae5"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("3d2f9750-2809-4b73-b20c-33ead56f055b"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("131e273b-a304-4352-87cc-0880c4c49c81"));

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("2f9bf8eb-ff1b-4daa-a000-c8af1fbecdbf"), "All about the latest technology trends.", "Technology" },
                    { new Guid("40011b40-5a23-4318-ad31-3a2974918906"), "Everything you need to know about front-end and back-end web development.", "Web Development" },
                    { new Guid("545183e8-9aad-482d-9dbb-1b917617df7a"), "Guides, tutorials, and best practices for software development.", "Programming" },
                    { new Guid("a711ae42-d38a-4e29-b9c5-6862a5a42296"), "Exploring AI, Machine Learning, and Data Science.", "Artificial Intelligence" },
                    { new Guid("d06095a4-85b5-4eb0-970a-9e01f5fd6798"), "Tips and techniques for working with SQL and NoSQL databases.", "Database Management" }
                });

            migrationBuilder.InsertData(
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("dd35132a-c9e9-4442-a63e-45207f9d8d0f"), "Posts related to C# programming language", "C#" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "Status", "UserName" },
                values: new object[] { new Guid("7bcf7a91-a9cb-4032-99a5-17c8a73aadb6"), "", "", new DateTime(1995, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Normal User", "user@example.com", "User@123", "", false, "user" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "RoleId", "Status", "UserName" },
                values: new object[] { new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), "", "", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin User", "admin@example.com", "Admin@123", "", new Guid("00000000-0000-0000-0000-000000000001"), false, "admin" });

            migrationBuilder.InsertData(
                table: "Post",
                columns: new[] { "Id", "AuthorId", "CategoryId", "Content", "PostedOn", "Published", "Title", "UserId", "ViewCount" },
                values: new object[,]
                {
                    { new Guid("5c4ff33e-709d-43ee-92de-4c8d9519c39e"), new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), new Guid("2f9bf8eb-ff1b-4daa-a000-c8af1fbecdbf"), "Artificial Intelligence is transforming the way we develop software. Let's explore the latest trends and predictions.", new DateTime(2025, 3, 20, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), true, "The Future of AI in Software Development", new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), 250 },
                    { new Guid("71e42297-f526-47a8-9c02-78ad34630683"), new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), new Guid("d06095a4-85b5-4eb0-970a-9e01f5fd6798"), "Web development is evolving fast. Here are the top 5 trends that will shape the industry in 2025.", new DateTime(2025, 3, 5, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), true, "Top 5 Web Development Trends in 2025", new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), 720 },
                    { new Guid("b572f7c4-4370-4f21-8c2e-a914cd15ffb7"), new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), new Guid("a711ae42-d38a-4e29-b9c5-6862a5a42296"), "In this guide, we will build a REST API from scratch using ASP.NET Core and best practices.", new DateTime(2025, 3, 10, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), true, "How to Build a REST API with ASP.NET Core", new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), 540 },
                    { new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), new Guid("2f9bf8eb-ff1b-4daa-a000-c8af1fbecdbf"), "This is the first post on JustBlog. Stay tuned for more amazing content!", new DateTime(2025, 3, 25, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), true, "Welcome to JustBlog", new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), 120 },
                    { new Guid("f3560c96-2ded-4a03-842d-fd9d4b7e96ea"), new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), new Guid("545183e8-9aad-482d-9dbb-1b917617df7a"), "If you're looking to enhance your C# programming skills, here are 10 essential tips to follow.", new DateTime(2025, 3, 15, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), true, "10 Tips to Improve Your C# Skills", new Guid("d0c36934-272e-4859-ae83-ad5e13604f1b"), 380 }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "CommentTime", "Content", "IsDeleted", "PostId", "UserId" },
                values: new object[] { new Guid("27b01fba-413c-4395-9084-9e450330ba54"), new DateTime(2025, 3, 25, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), "This is a great post!", false, new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("7bcf7a91-a9cb-4032-99a5-17c8a73aadb6") });

            migrationBuilder.InsertData(
                table: "PostTag",
                columns: new[] { "PostId", "TagId" },
                values: new object[] { new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("dd35132a-c9e9-4442-a63e-45207f9d8d0f") });

            migrationBuilder.InsertData(
                table: "Rate",
                columns: new[] { "PostId", "UserId", "CreatedDate", "Score" },
                values: new object[] { new Guid("e5fd9563-6548-4064-b3a2-6346c98c0bc6"), new Guid("7bcf7a91-a9cb-4032-99a5-17c8a73aadb6"), new DateTime(2025, 3, 25, 9, 59, 55, 542, DateTimeKind.Local).AddTicks(2137), 5 });
        }
    }
}
