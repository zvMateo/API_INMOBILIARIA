using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inmobiliaria_API.Migrations
{
    /// <inheritdoc />
    public partial class AddActiveToPropertiesai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_propertiesimagesai_Propertiesai_propertyid",
                table: "propertiesimagesai");

            migrationBuilder.DropTable(
                name: "propertiesai");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Propertiesai_TempId",
                table: "Propertiesai");

            migrationBuilder.RenameTable(
                name: "Propertiesai",
                newName: "propertiesai");

            migrationBuilder.RenameColumn(
                name: "Zoneid",
                table: "propertiesai",
                newName: "zoneid");

            migrationBuilder.RenameColumn(
                name: "Typepropertyid",
                table: "propertiesai",
                newName: "typepropertyid");

            migrationBuilder.RenameColumn(
                name: "Operationpropertyid",
                table: "propertiesai",
                newName: "operationpropertyid");

            migrationBuilder.RenameColumn(
                name: "Currencyid",
                table: "propertiesai",
                newName: "currencyid");

            migrationBuilder.RenameColumn(
                name: "TempId",
                table: "propertiesai",
                newName: "id");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "propertiesai",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<bool>(
                name: "active",
                table: "propertiesai",
                type: "boolean",
                nullable: true,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "detail",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "furnished",
                table: "propertiesai",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "lat",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "lng",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "propertiesai",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "parking",
                table: "propertiesai",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "pet",
                table: "propertiesai",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "price",
                table: "propertiesai",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "room",
                table: "propertiesai",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "size",
                table: "propertiesai",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "terrace",
                table: "propertiesai",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whatsapp",
                table: "propertiesai",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "propertiesai_pkey",
                table: "propertiesai",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_currencyid",
                table: "propertiesai",
                column: "currencyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_operationpropertyid",
                table: "propertiesai",
                column: "operationpropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_typepropertyid",
                table: "propertiesai",
                column: "typepropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_zoneid",
                table: "propertiesai",
                column: "zoneid");

            migrationBuilder.AddForeignKey(
                name: "FK_propertiesimagesai_propertiesai_propertyid",
                table: "propertiesimagesai",
                column: "propertyid",
                principalTable: "propertiesai",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_propertiesimagesai_propertiesai_propertyid",
                table: "propertiesimagesai");

            migrationBuilder.DropPrimaryKey(
                name: "propertiesai_pkey",
                table: "propertiesai");

            migrationBuilder.DropIndex(
                name: "IX_propertiesai_currencyid",
                table: "propertiesai");

            migrationBuilder.DropIndex(
                name: "IX_propertiesai_operationpropertyid",
                table: "propertiesai");

            migrationBuilder.DropIndex(
                name: "IX_propertiesai_typepropertyid",
                table: "propertiesai");

            migrationBuilder.DropIndex(
                name: "IX_propertiesai_zoneid",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "active",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "address",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "detail",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "email",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "furnished",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "lat",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "lng",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "name",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "parking",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "pet",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "price",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "room",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "size",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "terrace",
                table: "propertiesai");

            migrationBuilder.DropColumn(
                name: "whatsapp",
                table: "propertiesai");

            migrationBuilder.RenameTable(
                name: "propertiesai",
                newName: "Propertiesai");

            migrationBuilder.RenameColumn(
                name: "zoneid",
                table: "Propertiesai",
                newName: "Zoneid");

            migrationBuilder.RenameColumn(
                name: "typepropertyid",
                table: "Propertiesai",
                newName: "Typepropertyid");

            migrationBuilder.RenameColumn(
                name: "operationpropertyid",
                table: "Propertiesai",
                newName: "Operationpropertyid");

            migrationBuilder.RenameColumn(
                name: "currencyid",
                table: "Propertiesai",
                newName: "Currencyid");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Propertiesai",
                newName: "TempId");

            migrationBuilder.AlterColumn<int>(
                name: "TempId",
                table: "Propertiesai",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Propertiesai_TempId",
                table: "Propertiesai",
                column: "TempId");

            migrationBuilder.CreateTable(
                name: "propertiesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    currencyid = table.Column<int>(type: "integer", nullable: true),
                    detail = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    furnished = table.Column<bool>(type: "boolean", nullable: true),
                    lat = table.Column<string>(type: "text", nullable: true),
                    lng = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    operationpropertyid = table.Column<int>(type: "integer", nullable: true),
                    parking = table.Column<bool>(type: "boolean", nullable: true),
                    pet = table.Column<bool>(type: "boolean", nullable: true),
                    price = table.Column<decimal>(type: "numeric", nullable: true),
                    room = table.Column<int>(type: "integer", nullable: true),
                    size = table.Column<decimal>(type: "numeric", nullable: true),
                    terrace = table.Column<bool>(type: "boolean", nullable: true),
                    typepropertyid = table.Column<int>(type: "integer", nullable: true),
                    whatsapp = table.Column<string>(type: "text", nullable: true),
                    zoneid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("propertiesai_pkey", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_currencyid",
                table: "propertiesai",
                column: "currencyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_operationpropertyid",
                table: "propertiesai",
                column: "operationpropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_typepropertyid",
                table: "propertiesai",
                column: "typepropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_zoneid",
                table: "propertiesai",
                column: "zoneid");

            migrationBuilder.AddForeignKey(
                name: "FK_propertiesimagesai_Propertiesai_propertyid",
                table: "propertiesimagesai",
                column: "propertyid",
                principalTable: "Propertiesai",
                principalColumn: "TempId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
