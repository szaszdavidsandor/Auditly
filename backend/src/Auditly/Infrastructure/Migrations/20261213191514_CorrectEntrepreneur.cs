using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CorrectEntrepreneur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Entrepreneurs_Iban",
                table: "Entrepreneurs");

            migrationBuilder.DropIndex(
                name: "IX_Entrepreneurs_Phone",
                table: "Entrepreneurs");

            migrationBuilder.DropColumn(
                name: "Iban",
                table: "Entrepreneurs");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Entrepreneurs");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Entrepreneurs",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Entrepreneurs");

            migrationBuilder.AddColumn<string>(
                name: "Iban",
                table: "Entrepreneurs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Entrepreneurs",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_Iban",
                table: "Entrepreneurs",
                column: "Iban",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_Phone",
                table: "Entrepreneurs",
                column: "Phone",
                unique: true);
        }
    }
}
