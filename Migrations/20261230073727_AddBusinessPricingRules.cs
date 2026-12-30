using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintHub.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessPricingRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessPricingRules",
                columns: table => new
                {
                    PricingRuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaterialType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    PricingMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    BatchSize = table.Column<int>(type: "integer", nullable: false),
                    MinimumBillableArea = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    AreaRoundingIncrement = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBySubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessPricingRules", x => x.PricingRuleId);
                    table.ForeignKey(
                        name: "FK_BusinessPricingRules_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "BusinessId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPricingRules_BusinessId_ProductType_MaterialType_S~1",
                table: "BusinessPricingRules",
                columns: new[] { "BusinessId", "ProductType", "MaterialType", "SizeCode", "PricingMethod", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPricingRules_BusinessId_ProductType_MaterialType_Si~",
                table: "BusinessPricingRules",
                columns: new[] { "BusinessId", "ProductType", "MaterialType", "SizeCode", "PricingMethod", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessPricingRules");
        }
    }
}
