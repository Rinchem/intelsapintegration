using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntelSap.Common.ReservationId.Migrations
{
    public partial class AddedOrderStatusaAndUpdatedUtc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReservationNumber",
                table: "ReservationIdStorages",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "OrderStatus",
                table: "ReservationIdStorages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ReservationIdStorages",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderStatus",
                table: "ReservationIdStorages");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ReservationIdStorages");

            migrationBuilder.AlterColumn<string>(
                name: "ReservationNumber",
                table: "ReservationIdStorages",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);
        }
    }
}
