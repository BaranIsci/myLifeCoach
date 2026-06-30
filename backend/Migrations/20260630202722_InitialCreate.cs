using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NippardCoach.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KnowledgeChunks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Topic = table.Column<string>(type: "TEXT", nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: false),
                    Source = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnowledgeChunks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    WeightKg = table.Column<double>(type: "REAL", nullable: false),
                    HeightCm = table.Column<double>(type: "REAL", nullable: false),
                    Goal = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "KnowledgeChunks",
                columns: new[] { "Id", "Content", "Source", "Topic" },
                values: new object[,]
                {
                    { 1, "Kas büyümesi için haftalık olarak kas grubu başına 10-20 set arası, haftada en az 2 kez aynı kas grubunu çalıştırmak ve her sette yetmezliğe yakın (RIR 0-3) çalışmak hipertrofi için belirleyici faktörlerdir.", "Jeff Nippard - Science of Hypertrophy", "hipertrofi" },
                    { 2, "Kas kütlesini korumak/artırmak için günlük protein alımı, vücut ağırlığının kilogram başına yaklaşık 1.6-2.2 gram arasında olmalı, gün içine dengeli şekilde dağıtılmalıdır.", "Jeff Nippard - Protein Intake Guide", "protein" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KnowledgeChunks");

            migrationBuilder.DropTable(
                name: "UserProfiles");
        }
    }
}
