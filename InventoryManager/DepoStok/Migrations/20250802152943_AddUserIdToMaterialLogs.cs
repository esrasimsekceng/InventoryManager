using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DepoStok.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToMaterialLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "MaterialLogs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialLogs_UserId",
                table: "MaterialLogs",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialLogs_AspNetUsers_UserId",
                table: "MaterialLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialLogs_AspNetUsers_UserId",
                table: "MaterialLogs");

            migrationBuilder.DropIndex(
                name: "IX_MaterialLogs_UserId",
                table: "MaterialLogs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MaterialLogs");
        }
    }
}
