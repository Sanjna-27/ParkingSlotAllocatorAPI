using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingSlotAllocatorAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddFloorName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FloorName",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FloorName",
                table: "Vehicles");
        }
    }
}
