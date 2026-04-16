using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class ant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MenuItemName",
                table: "MenuItems");

            migrationBuilder.RenameColumn(
                name: "OrderQuantity",
                table: "Orders",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "Orders",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "MenuItemPrice",
                table: "MenuItems",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "MenuItemId",
                table: "MenuItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Categorys",
                newName: "Id");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "MenuItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "MenuItems");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "Orders",
                newName: "OrderQuantity");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Orders",
                newName: "OrderId");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "MenuItems",
                newName: "MenuItemPrice");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "MenuItems",
                newName: "MenuItemId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Categorys",
                newName: "CategoryId");

            migrationBuilder.AddColumn<string>(
                name: "MenuItemName",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
