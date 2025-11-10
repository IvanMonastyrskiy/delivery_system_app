using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliverySystemApp.Migrations
{
    /// <inheritdoc />
    public partial class warehouseLogNormalizeAttr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WarehouseLogs",
                table: "WarehouseLogs");

            migrationBuilder.RenameTable(
                name: "WarehouseLogs",
                newName: "warehouse_logs");

            migrationBuilder.RenameColumn(
                name: "Timestamp",
                table: "warehouse_logs",
                newName: "timestamp");

            migrationBuilder.RenameColumn(
                name: "Action",
                table: "warehouse_logs",
                newName: "action");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "warehouse_logs",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "WarehouseName",
                table: "warehouse_logs",
                newName: "warehouse_name");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "warehouse_logs",
                newName: "warehouse_id");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "warehouse_logs",
                newName: "user_name");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "warehouse_logs",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "warehouse_logs",
                newName: "product_name");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "warehouse_logs",
                newName: "product_id");

            migrationBuilder.RenameColumn(
                name: "OldQuantity",
                table: "warehouse_logs",
                newName: "old_quantity");

            migrationBuilder.RenameColumn(
                name: "NewQuantity",
                table: "warehouse_logs",
                newName: "new_quantity");

            migrationBuilder.AddPrimaryKey(
                name: "PK_warehouse_logs",
                table: "warehouse_logs",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_warehouse_logs",
                table: "warehouse_logs");

            migrationBuilder.RenameTable(
                name: "warehouse_logs",
                newName: "WarehouseLogs");

            migrationBuilder.RenameColumn(
                name: "timestamp",
                table: "WarehouseLogs",
                newName: "Timestamp");

            migrationBuilder.RenameColumn(
                name: "action",
                table: "WarehouseLogs",
                newName: "Action");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "WarehouseLogs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "warehouse_name",
                table: "WarehouseLogs",
                newName: "WarehouseName");

            migrationBuilder.RenameColumn(
                name: "warehouse_id",
                table: "WarehouseLogs",
                newName: "WarehouseId");

            migrationBuilder.RenameColumn(
                name: "user_name",
                table: "WarehouseLogs",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "WarehouseLogs",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "product_name",
                table: "WarehouseLogs",
                newName: "ProductName");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "WarehouseLogs",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "old_quantity",
                table: "WarehouseLogs",
                newName: "OldQuantity");

            migrationBuilder.RenameColumn(
                name: "new_quantity",
                table: "WarehouseLogs",
                newName: "NewQuantity");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WarehouseLogs",
                table: "WarehouseLogs",
                column: "Id");
        }
    }
}
