using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ETL.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class SalesDw_initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dim");

            migrationBuilder.EnsureSchema(
                name: "fact");

            migrationBuilder.CreateTable(
                name: "Customer",
                schema: "dim",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    RegistrationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__A4AE64D81293949F", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Location",
                schema: "dim",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Location__E7FEA497AFBF9BB5", x => x.LocationId);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatus",
                schema: "dim",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__OrderSta__C8EE2063347B0167", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                schema: "dim",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StandardPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product__B40CC6CD44832EE9", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                schema: "fact",
                columns: table => new
                {
                    SalesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TimeId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m),
                    TotalAmount = table.Column<decimal>(type: "decimal(22,2)", nullable: true, computedColumnSql: "([Quantity]*[UnitPrice]-[DiscountAmount])", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Sales__C952FB32B40941B6", x => x.SalesId);
                });

            migrationBuilder.CreateTable(
                name: "Time",
                schema: "dim",
                columns: table => new
                {
                    TimeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                    FullDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DayNumber = table.Column<int>(type: "int", nullable: false),
                    MonthNumber = table.Column<int>(type: "int", nullable: false),
                    MonthName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    QuarterNumber = table.Column<int>(type: "int", nullable: false),
                    YearNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Time__E04ED9476C259A71", x => x.TimeId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customer",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Location",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "OrderStatus",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Product",
                schema: "dim");

            migrationBuilder.DropTable(
                name: "Sales",
                schema: "fact");

            migrationBuilder.DropTable(
                name: "Time",
                schema: "dim");
        }
    }
}
