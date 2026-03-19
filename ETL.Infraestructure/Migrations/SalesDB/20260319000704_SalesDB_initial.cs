using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ETL.Infraestructure.Migrations.SalesDB
{
    /// <inheritdoc />
    public partial class SalesDB_initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dim");

            migrationBuilder.EnsureSchema(
                name: "fact");

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "dim",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Category__19093A0BBC8128A2", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "City",
                schema: "dim",
                columns: table => new
                {
                    CityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__City__F2D21B76AA3CDE1E", x => x.CityId);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                schema: "dim",
                columns: table => new
                {
                    CountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Country__10D1609F8886FBCA", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                schema: "dim",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__A4AE64D83BD11576", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                schema: "fact",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(21,2)", nullable: true, computedColumnSql: "([Quantity]*[UnitPrice])", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => new { x.OrderId, x.ProductId });
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                schema: "fact",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderYear = table.Column<int>(type: "int", nullable: true, computedColumnSql: "(datepart(year,[OrderDate]))", stored: true),
                    OrderMonth = table.Column<int>(type: "int", nullable: true, computedColumnSql: "(datepart(month,[OrderDate]))", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Orders__C3905BCFC116D668", x => x.OrderId);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatus",
                schema: "dim",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__OrderSta__C8EE2063C345663D", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Phone",
                schema: "dim",
                columns: table => new
                {
                    PhoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Phone__F3EE4BB0F2092736", x => x.PhoneId);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                schema: "dim",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product__B40CC6CDCC932D4F", x => x.ProductId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Category",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "City",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Country",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Customer",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "OrderDetails",
                schema: "fact");

            migrationBuilder.DropTable(
                name: "Orders",
                schema: "fact");

            migrationBuilder.DropTable(
                name: "OrderStatus",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Phone",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Product",
                schema: "dim");
        }
    }
}
