using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimpleCarStore.Migrations
{
    /// <inheritdoc />
    public partial class AddIconURLToBrands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IconURL",
                table: "Brands",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IconURL",
                table: "Brands");
        }
    }
}
