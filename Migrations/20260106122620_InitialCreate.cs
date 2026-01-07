using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContestSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbParticipants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "DateTime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbParticipants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbWinners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParticipantId = table.Column<int>(type: "int", nullable: false),
                    DrawDate = table.Column<DateTime>(type: "DateTime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbWinners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbWinners_TbParticipants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "TbParticipants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbParticipants_Email",
                table: "TbParticipants",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbWinners_ParticipantId",
                table: "TbWinners",
                column: "ParticipantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbWinners");

            migrationBuilder.DropTable(
                name: "TbParticipants");
        }
    }
}
