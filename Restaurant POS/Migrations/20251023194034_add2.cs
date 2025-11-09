using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant_POS.Migrations
{
    /// <inheritdoc />
    public partial class add2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "قهوة، شاي، وغيرها", true, "مشروبات ساخنة" },
                    { 2, "عصائر ومياه غازية", true, "مشروبات باردة" },
                    { 3, "أطباق رئيسية", true, "وجبات رئيسية" },
                    { 4, "مقبلات متنوعة", true, "مقبلات" },
                    { 5, "حلويات شرقية وغربية", true, "حلويات" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Username" },
                values: new object[] { 1, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8352), "admin@restaurant.com", "المدير العام", true, "12345", "admin" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImagePath", "IsActive", "Name", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8801), "قهوة تركية أصيلة", null, true, "قهوة تركية", 15.00m, 100 },
                    { 2, 1, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8819), "شاي أخضر بالنعناع الطازج", null, true, "شاي بالنعناع", 10.00m, 100 },
                    { 3, 1, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8825), "كابتشينو إيطالي", null, true, "كابتشينو", 25.00m, 100 },
                    { 4, 2, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8834), "عصير برتقال طبيعي 100%", null, true, "عصير برتقال طازج", 20.00m, 50 },
                    { 5, 2, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8840), "عصير مانجو طبيعي", null, true, "عصير مانجو", 22.00m, 50 },
                    { 6, 2, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8846), "مشروب غازي 330 مل", null, true, "كوكاكولا", 8.00m, 200 },
                    { 7, 3, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8852), "كشري مصري أصلي", null, true, "كشري", 30.00m, 30 },
                    { 8, 3, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8858), "فتة باللحم", null, true, "فتة", 50.00m, 20 },
                    { 9, 3, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8865), "محشي ورق عنب وكوسة", null, true, "محشي", 45.00m, 25 },
                    { 10, 4, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8871), "سلطة طازجة", null, true, "سلطة خضراء", 15.00m, 40 },
                    { 11, 4, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8877), "بابا غنوج بالطحينة", null, true, "بابا غنوج", 18.00m, 35 },
                    { 12, 4, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8883), "حمص بالطحينة", null, true, "حمص", 18.00m, 35 },
                    { 13, 5, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8889), "كنافة نابلسية", null, true, "كنافة", 35.00m, 20 },
                    { 14, 5, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8895), "بسبوسة بالقشطة", null, true, "بسبوسة", 25.00m, 30 },
                    { 15, 5, new DateTime(2025, 10, 23, 22, 40, 31, 131, DateTimeKind.Local).AddTicks(8901), "أم علي بالمكسرات", null, true, "أم علي", 30.00m, 25 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
