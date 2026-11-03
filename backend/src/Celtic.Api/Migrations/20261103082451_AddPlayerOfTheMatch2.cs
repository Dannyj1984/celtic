using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Celtic.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerOfTheMatch2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PlayerOfTheMatch2Id",
                table: "Matches",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_PlayerOfTheMatch2Id",
                table: "Matches",
                column: "PlayerOfTheMatch2Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Players_PlayerOfTheMatch2Id",
                table: "Matches",
                column: "PlayerOfTheMatch2Id",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Players_PlayerOfTheMatch2Id",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_PlayerOfTheMatch2Id",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "PlayerOfTheMatch2Id",
                table: "Matches");
        }
    }
}
