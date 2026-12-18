using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MentorMatch.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjoutEvaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NoteGlobale = table.Column<int>(type: "INTEGER", nullable: false),
                    CommentaireMentor = table.Column<string>(type: "TEXT", nullable: false),
                    CommentaireEtudiant = table.Column<string>(type: "TEXT", nullable: false),
                    DemandeMentoratId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evaluation_DemandesMentorat_DemandeMentoratId",
                        column: x => x.DemandeMentoratId,
                        principalTable: "DemandesMentorat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_DemandeMentoratId",
                table: "Evaluation",
                column: "DemandeMentoratId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Evaluation");
        }
    }
}
