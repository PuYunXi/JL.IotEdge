using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JL.IotEdge.Migrations
{
    /// <inheritdoc />
    public partial class remove_col_DriverId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverId",
                table: "Devices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DriverId",
                table: "Devices",
                type: "TEXT",
                nullable: true);
        }
    }
}
