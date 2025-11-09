using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkingMVC.Migrations
{
    /// <inheritdoc />
    public partial class DeletedAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isDeleted",
                table: "tblCategories",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isDeleted",
                table: "tblCategories");
        }
    }
}
