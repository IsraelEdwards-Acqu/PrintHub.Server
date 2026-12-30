using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintHub.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountBusinessOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerSubject",
                table: "Businesses",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_OwnerSubject",
                table: "Businesses",
                column: "OwnerSubject",
                unique: true,
                filter: "\"OwnerSubject\" <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Businesses_OwnerSubject",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "OwnerSubject",
                table: "Businesses");
        }
    }
}
