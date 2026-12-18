using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MakeupStore.Migrations;

/// <inheritdoc />
public partial class _20261218111602_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Brand = table.Column<string>(type: "nvarchar(60)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Category = table.Column<string>(type: "nvarchar(20)", nullable: false),
                Shade = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImagePath = table.Column<string>(type: "nvarchar(300)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductID);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(500)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "User")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserID);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: true),
                ProductID = table.Column<int>(type: "int", nullable: true),
                ProductTitle = table.Column<string>(type: "nvarchar(200)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CustomerName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Phone = table.Column<string>(type: "nvarchar(20)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", nullable: false),
                City = table.Column<string>(type: "nvarchar(60)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", nullable: false),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderID);
                table.ForeignKey(
                    name: "FK_Orders_Products_ProductID",
                    column: x => x.ProductID,
                    principalTable: "Products",
                    principalColumn: "ProductID",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Orders_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Orders_ProductID",
            table: "Orders",
            column: "ProductID");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UserID",
            table: "Orders",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
