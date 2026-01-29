using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JL.IotEdge.Migrations
{
    /// <inheritdoc />
    public partial class add_col_Access : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EndianType",
                table: "Variables",
                newName: "Endian");

            migrationBuilder.AddColumn<int>(
                name: "Access",
                table: "Variables",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Access",
                table: "Variables");

            migrationBuilder.RenameColumn(
                name: "Endian",
                table: "Variables",
                newName: "EndianType");
        }
    }
}
