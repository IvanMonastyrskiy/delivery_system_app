using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliverySystemApp.Migrations
{
    /// <inheritdoc />
    public partial class TotalPriceAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "total_price",
                table: "orders",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_price",
                table: "orders");
        }
    }
}
