using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ecommerce.Module.User.Migrations
{
    /// <inheritdoc />
    public partial class AddCitiesProvinceCountry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BillingAddress",
                table: "Users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BillingAddress2",
                table: "Users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "IdCity",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdCountry",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdProvince",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Users",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provinces_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ProvinceId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Argentina" },
                    { 2, "México" },
                    { 3, "España" },
                    { 4, "Colombia" },
                    { 5, "Chile" }
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Buenos Aires" },
                    { 2, 1, "Córdoba" },
                    { 3, 1, "Santa Fe" },
                    { 4, 1, "Mendoza" },
                    { 5, 2, "Ciudad de México" },
                    { 6, 2, "Jalisco" },
                    { 7, 2, "Nuevo León" },
                    { 8, 2, "Puebla" },
                    { 9, 3, "Madrid" },
                    { 10, 3, "Cataluña" },
                    { 11, 3, "Andalucía" },
                    { 12, 3, "Valencia" },
                    { 13, 4, "Cundinamarca" },
                    { 14, 4, "Antioquia" },
                    { 15, 4, "Valle del Cauca" },
                    { 16, 4, "Atlántico" },
                    { 17, 5, "Región Metropolitana" },
                    { 18, 5, "Valparaíso" },
                    { 19, 5, "Biobío" },
                    { 20, 5, "Araucanía" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "Name", "ProvinceId" },
                values: new object[,]
                {
                    { 1, "San Miguel", 1 },
                    { 2, "La Matanza", 1 },
                    { 3, "Capital Federal", 1 },
                    { 4, "La Plata", 1 },
                    { 5, "Mar del Plata", 1 },
                    { 6, "Córdoba Capital", 2 },
                    { 7, "Villa María", 2 },
                    { 8, "Río Cuarto", 2 },
                    { 9, "Rosario", 3 },
                    { 10, "Santa Fe Capital", 3 },
                    { 11, "Mendoza Capital", 4 },
                    { 12, "San Rafael", 4 },
                    { 13, "Ciudad de México", 5 },
                    { 14, "Iztapalapa", 5 },
                    { 15, "Gustavo A. Madero", 5 },
                    { 16, "Guadalajara", 6 },
                    { 17, "Zapopan", 6 },
                    { 18, "Tlaquepaque", 6 },
                    { 19, "Monterrey", 7 },
                    { 20, "San Pedro Garza García", 7 },
                    { 21, "Puebla de Zaragoza", 8 },
                    { 22, "Cholula", 8 },
                    { 23, "Madrid", 9 },
                    { 24, "Móstoles", 9 },
                    { 25, "Alcalá de Henares", 9 },
                    { 26, "Barcelona", 10 },
                    { 27, "Badalona", 10 },
                    { 28, "Sabadell", 10 },
                    { 29, "Sevilla", 11 },
                    { 30, "Málaga", 11 },
                    { 31, "Córdoba", 11 },
                    { 32, "Valencia", 12 },
                    { 33, "Alicante", 12 },
                    { 34, "Bogotá", 13 },
                    { 35, "Soacha", 13 },
                    { 36, "Chía", 13 },
                    { 37, "Medellín", 14 },
                    { 38, "Bello", 14 },
                    { 39, "Itagüí", 14 },
                    { 40, "Cali", 15 },
                    { 41, "Palmira", 15 },
                    { 42, "Barranquilla", 16 },
                    { 43, "Soledad", 16 },
                    { 44, "Santiago", 17 },
                    { 45, "Puente Alto", 17 },
                    { 46, "Maipú", 17 },
                    { 47, "Valparaíso", 18 },
                    { 48, "Viña del Mar", 18 },
                    { 49, "Concepción", 19 },
                    { 50, "Talcahuano", 19 },
                    { 51, "Temuco", 20 },
                    { 52, "Villarrica", 20 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdCity",
                table: "Users",
                column: "IdCity");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdCountry",
                table: "Users",
                column: "IdCountry");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdProvince",
                table: "Users",
                column: "IdProvince");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_ProvinceId",
                table: "Cities",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_CountryId",
                table: "Provinces",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Cities_IdCity",
                table: "Users",
                column: "IdCity",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Countries_IdCountry",
                table: "Users",
                column: "IdCountry",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Provinces_IdProvince",
                table: "Users",
                column: "IdProvince",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Cities_IdCity",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Countries_IdCountry",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Provinces_IdProvince",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Users_IdCity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_IdCountry",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_IdProvince",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BillingAddress",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BillingAddress2",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IdCity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IdCountry",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IdProvince",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Users");
        }
    }
}
