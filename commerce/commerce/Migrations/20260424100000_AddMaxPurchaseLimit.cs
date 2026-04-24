using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace commerce.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxPurchaseLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxPurchaseLimit",
                table: "Product",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxPurchaseLimit",
                table: "Product");
        }
    }
}
