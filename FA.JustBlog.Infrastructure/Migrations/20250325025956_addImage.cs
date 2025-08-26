using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FA.JustBlog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("61359fd0-e850-4656-96ea-dfc854655e1a"));

            migrationBuilder.DeleteData(
                table: "Comment",
                keyColumn: "Id",
                keyValue: new Guid("733fd50f-a5f2-4b88-9f19-e87704726b77"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("28f71f69-c654-4ea1-a680-4e265b16725f"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("4859bf61-4868-48c2-98e9-9d2fe0fe1940"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("9efc08c2-cdba-4071-81b0-2fbf980d6a8e"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("ff8e6a99-8db2-45d1-ac27-d52aa78b7019"));

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostId", "TagId" },
                keyValues: new object[] { new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("612fb397-cd85-455c-b383-80e0e0ef3682") });

            migrationBuilder.DeleteData(
                table: "Rate",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("76b1b604-e961-4a62-9e3a-4b6248a7cf79") });

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("3a296c93-f63a-4dcf-81d4-5e7aec78fe99"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("5cea8393-9f9f-4a99-95da-c15a98861d8c"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("712b128c-3945-49b9-b632-0e142401ebd9"));

            migrationBuilder.DeleteData(
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"));

            migrationBuilder.DeleteData(
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("612fb397-cd85-455c-b383-80e0e0ef3682"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("76b1b604-e961-4a62-9e3a-4b6248a7cf79"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("6de72283-619d-4a12-908d-bdf44a4c4622"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"));

            migrationBuilder.CreateTable(
                name: "ImageFile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileData = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateBy = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageFile", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImageFile");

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
                    { new Guid("3a296c93-f63a-4dcf-81d4-5e7aec78fe99"), "Guides, tutorials, and best practices for software development.", "Programming" },
                    { new Guid("5cea8393-9f9f-4a99-95da-c15a98861d8c"), "Tips and techniques for working with SQL and NoSQL databases.", "Database Management" },
                    { new Guid("61359fd0-e850-4656-96ea-dfc854655e1a"), "Everything you need to know about front-end and back-end web development.", "Web Development" },
                    { new Guid("6de72283-619d-4a12-908d-bdf44a4c4622"), "All about the latest technology trends.", "Technology" },
                    { new Guid("712b128c-3945-49b9-b632-0e142401ebd9"), "Exploring AI, Machine Learning, and Data Science.", "Artificial Intelligence" }
                });

            migrationBuilder.InsertData(
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("612fb397-cd85-455c-b383-80e0e0ef3682"), "Posts related to C# programming language", "C#" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "RoleId", "Status", "UserName" },
                values: new object[] { new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), "", "", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin User", "admin@example.com", "Admin@123", "", new Guid("00000000-0000-0000-0000-000000000001"), false, "admin" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Avatar", "DateOfBirth", "DisplayName", "Email", "Password", "Phone", "Status", "UserName" },
                values: new object[] { new Guid("76b1b604-e961-4a62-9e3a-4b6248a7cf79"), "", "", new DateTime(1995, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Normal User", "user@example.com", "User@123", "", false, "user" });

            migrationBuilder.InsertData(
                table: "Post",
                columns: new[] { "Id", "AuthorId", "CategoryId", "Content", "PostedOn", "Published", "Title", "UserId", "ViewCount" },
                values: new object[,]
                {
                    { new Guid("28f71f69-c654-4ea1-a680-4e265b16725f"), new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), new Guid("5cea8393-9f9f-4a99-95da-c15a98861d8c"), "Web development is evolving fast. Here are the top 5 trends that will shape the industry in 2025.", new DateTime(2025, 3, 4, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), true, "Top 5 Web Development Trends in 2025", new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), 720 },
                    { new Guid("4859bf61-4868-48c2-98e9-9d2fe0fe1940"), new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), new Guid("3a296c93-f63a-4dcf-81d4-5e7aec78fe99"), "If you're looking to enhance your C# programming skills, here are 10 essential tips to follow.", new DateTime(2025, 3, 14, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), true, "10 Tips to Improve Your C# Skills", new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), 380 },
                    { new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), new Guid("6de72283-619d-4a12-908d-bdf44a4c4622"), "This is the first post on JustBlog. Stay tuned for more amazing content!", new DateTime(2025, 3, 24, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), true, "Welcome to JustBlog", new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), 120 },
                    { new Guid("9efc08c2-cdba-4071-81b0-2fbf980d6a8e"), new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), new Guid("712b128c-3945-49b9-b632-0e142401ebd9"), "In this guide, we will build a REST API from scratch using ASP.NET Core and best practices.", new DateTime(2025, 3, 9, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), true, "How to Build a REST API with ASP.NET Core", new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), 540 },
                    { new Guid("ff8e6a99-8db2-45d1-ac27-d52aa78b7019"), new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), new Guid("6de72283-619d-4a12-908d-bdf44a4c4622"), "Artificial Intelligence is transforming the way we develop software. Let's explore the latest trends and predictions.", new DateTime(2025, 3, 19, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), true, "The Future of AI in Software Development", new Guid("20d274ef-76c5-4bf0-a930-f6ff380453b3"), 250 }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "CommentTime", "Content", "IsDeleted", "PostId", "UserId" },
                values: new object[] { new Guid("733fd50f-a5f2-4b88-9f19-e87704726b77"), new DateTime(2025, 3, 24, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), "This is a great post!", false, new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("76b1b604-e961-4a62-9e3a-4b6248a7cf79") });

            migrationBuilder.InsertData(
                table: "PostTag",
                columns: new[] { "PostId", "TagId" },
                values: new object[] { new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("612fb397-cd85-455c-b383-80e0e0ef3682") });

            migrationBuilder.InsertData(
                table: "Rate",
                columns: new[] { "PostId", "UserId", "CreatedDate", "Score" },
                values: new object[] { new Guid("57bfbfae-f446-47f8-adf4-32f9aaf10c1e"), new Guid("76b1b604-e961-4a62-9e3a-4b6248a7cf79"), new DateTime(2025, 3, 24, 15, 31, 18, 563, DateTimeKind.Local).AddTicks(3248), 5 });
        }
    }
}
