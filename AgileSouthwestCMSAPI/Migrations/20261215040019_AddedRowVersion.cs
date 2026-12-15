using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgileSouthwestCMSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddedRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "product_images");

            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "product_images",
                type: "rowversion",
                rowVersion: true,
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "product_images");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "product_images",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);
        }

    }
}
