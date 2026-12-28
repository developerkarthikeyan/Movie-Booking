using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movie_booking.Migrations
{
    /// <inheritdoc />
    public partial class addlocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TheaterLocation",
                table: "Theatres");

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Theatres",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocationsLocationId",
                table: "Theatres",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.LocationId);
                });

            migrationBuilder.CreateTable(
                name: "MovieLoactions",
                columns: table => new
                {
                    MovieLoactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    LocationsLocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieLoactions", x => x.MovieLoactionId);
                    table.ForeignKey(
                        name: "FK_MovieLoactions_Locations_LocationsLocationId",
                        column: x => x.LocationsLocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieLoactions_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "MovieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Theatres_LocationsLocationId",
                table: "Theatres",
                column: "LocationsLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieLoactions_LocationsLocationId",
                table: "MovieLoactions",
                column: "LocationsLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieLoactions_MovieId",
                table: "MovieLoactions",
                column: "MovieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Theatres_Locations_LocationsLocationId",
                table: "Theatres",
                column: "LocationsLocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Theatres_Locations_LocationsLocationId",
                table: "Theatres");

            migrationBuilder.DropTable(
                name: "MovieLoactions");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Theatres_LocationsLocationId",
                table: "Theatres");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Theatres");

            migrationBuilder.DropColumn(
                name: "LocationsLocationId",
                table: "Theatres");

            migrationBuilder.AddColumn<string>(
                name: "TheaterLocation",
                table: "Theatres",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
