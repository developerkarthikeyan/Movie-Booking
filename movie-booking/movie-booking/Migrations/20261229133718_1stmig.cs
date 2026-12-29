using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movie_booking.Migrations
{
    /// <inheritdoc />
    public partial class _1stmig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Theatres_Locations_LocationsLocationId",
                table: "Theatres");

            migrationBuilder.DropIndex(
                name: "IX_Theatres_LocationsLocationId",
                table: "Theatres");

            migrationBuilder.DropColumn(
                name: "LocationsLocationId",
                table: "Theatres");

            migrationBuilder.CreateIndex(
                name: "IX_Theatres_LocationId",
                table: "Theatres",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Theatres_Locations_LocationId",
                table: "Theatres",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Theatres_Locations_LocationId",
                table: "Theatres");

            migrationBuilder.DropIndex(
                name: "IX_Theatres_LocationId",
                table: "Theatres");

            migrationBuilder.AddColumn<int>(
                name: "LocationsLocationId",
                table: "Theatres",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Theatres_LocationsLocationId",
                table: "Theatres",
                column: "LocationsLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Theatres_Locations_LocationsLocationId",
                table: "Theatres",
                column: "LocationsLocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
