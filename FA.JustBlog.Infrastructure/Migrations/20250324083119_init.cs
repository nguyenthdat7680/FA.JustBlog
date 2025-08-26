using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FA.JustBlog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tag", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("00000000-0000-0000-0000-000000000002")),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Post",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    Published = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Post", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Post_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Post_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommentTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    UpdateBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_Post_PostId",
                        column: x => x.PostId,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comment_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PostTag",
                columns: table => new
                {
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTag", x => new { x.PostId, x.TagId });
                    table.ForeignKey(
                        name: "FK_PostTag_Post_PostId",
                        column: x => x.PostId,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PostTag_Tag_TagId",
                        column: x => x.TagId,
                        principalTable: "Tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rate",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rate", x => new { x.UserId, x.PostId });
                    table.ForeignKey(
                        name: "FK_Rate_Post_PostId",
                        column: x => x.PostId,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rate_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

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
                table: "Role",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Administrator role", "Admin" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Regular user role", "User" }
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

            migrationBuilder.CreateIndex(
                name: "IX_Comment_PostId",
                table: "Comment",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserId",
                table: "Comment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Post_CategoryId",
                table: "Post",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Post_UserId",
                table: "Post",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PostTag_TagId",
                table: "PostTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Rate_PostId",
                table: "Rate",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_User_RoleId",
                table: "User",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropTable(
                name: "PostTag");

            migrationBuilder.DropTable(
                name: "Rate");

            migrationBuilder.DropTable(
                name: "Tag");

            migrationBuilder.DropTable(
                name: "Post");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Role");
        }
    }
}
