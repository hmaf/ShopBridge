using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopBridge.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexForCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                table: "Categories",
                type: "text",
                nullable: true,
                computedColumnSql: "lower(\"Name\")",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Parent_Name",
                table: "Categories",
                columns: new[] { "ParentId", "NormalizedName" },
                unique: true,
                filter: "\"ParentId\" IS NOT NULL AND \"DDate\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Root_Name",
                table: "Categories",
                column: "NormalizedName",
                unique: true,
                filter: "\"ParentId\" IS NULL AND \"DDate\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Parent_Name",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Root_Name",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                table: "Categories");
        }
    }
}
