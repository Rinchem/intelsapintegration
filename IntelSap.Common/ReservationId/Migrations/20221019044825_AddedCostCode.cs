using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntelSap.Common.ReservationId.Migrations
{
    public partial class AddedCostCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OrderNumber",
                table: "ReservationIdStorages",
                newName: "OrderName");

            migrationBuilder.AddColumn<string>(
                name: "CostCode",
                table: "ReservationIdStorages",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostCode",
                table: "ReservationIdStorages");

            migrationBuilder.RenameColumn(
                name: "OrderName",
                table: "ReservationIdStorages",
                newName: "OrderNumber");
        }
    }
}
