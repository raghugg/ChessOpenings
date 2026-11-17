using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChessOpenings.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEcoCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EcoCode",
                table: "Opening",
                type: "TEXT",
                maxLength: 3,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EcoCode",
                table: "Opening");
        }
    }
}
