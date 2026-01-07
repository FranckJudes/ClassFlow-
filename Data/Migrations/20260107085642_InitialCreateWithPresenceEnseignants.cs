using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassFlow.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithPresenceEnseignants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PresenceEnseignants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SessionId = table.Column<int>(type: "INTEGER", nullable: false),
                    EnseignantId = table.Column<string>(type: "TEXT", nullable: false),
                    EstPresent = table.Column<bool>(type: "INTEGER", nullable: false),
                    ALEheure = table.Column<bool>(type: "INTEGER", nullable: false),
                    NoteDelegue = table.Column<int>(type: "INTEGER", nullable: false),
                    Commentaire = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DelegueId = table.Column<string>(type: "TEXT", nullable: false),
                    DateNotation = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresenceEnseignants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresenceEnseignants_AspNetUsers_DelegueId",
                        column: x => x.DelegueId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PresenceEnseignants_AspNetUsers_EnseignantId",
                        column: x => x.EnseignantId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PresenceEnseignants_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEnseignants_DelegueId",
                table: "PresenceEnseignants",
                column: "DelegueId");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEnseignants_EnseignantId",
                table: "PresenceEnseignants",
                column: "EnseignantId");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEnseignants_SessionId",
                table: "PresenceEnseignants",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PresenceEnseignants");
        }
    }
}
