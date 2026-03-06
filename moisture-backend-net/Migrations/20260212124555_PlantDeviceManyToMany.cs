using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Moisture.Backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class PlantDeviceManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Plants_PlantId",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_PlantId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "PlantId",
                table: "Devices");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Devices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PlantDevice",
                columns: table => new
                {
                    DeviceId = table.Column<int>(type: "integer", nullable: false),
                    PlantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantDevice", x => new { x.DeviceId, x.PlantId });
                    table.ForeignKey(
                        name: "FK_PlantDevice_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlantDevice_Plants_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlantDevice_PlantId",
                table: "PlantDevice",
                column: "PlantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlantDevice");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Devices");

            migrationBuilder.AddColumn<int>(
                name: "PlantId",
                table: "Devices",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_PlantId",
                table: "Devices",
                column: "PlantId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Plants_PlantId",
                table: "Devices",
                column: "PlantId",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
