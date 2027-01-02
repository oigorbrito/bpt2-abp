using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BomPraTi.Marketplace.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeadContactKeyHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactKeyHash",
                table: "MarketplaceLeads",
                type: "character(64)",
                fixedLength: true,
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceLeads_ListingId_ContactKeyHash_CreatedAtUtc",
                table: "MarketplaceLeads",
                columns: new[] { "ListingId", "ContactKeyHash", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceLeads_ListingId_UserId_CreatedAtUtc",
                table: "MarketplaceLeads",
                columns: new[] { "ListingId", "UserId", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MarketplaceLeads_ListingId_ContactKeyHash_CreatedAtUtc",
                table: "MarketplaceLeads");

            migrationBuilder.DropIndex(
                name: "IX_MarketplaceLeads_ListingId_UserId_CreatedAtUtc",
                table: "MarketplaceLeads");

            migrationBuilder.DropColumn(
                name: "ContactKeyHash",
                table: "MarketplaceLeads");
        }
    }
}
