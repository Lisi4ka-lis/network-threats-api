using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetworkThreats.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mitigation_methods",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    short_description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mitigation_methods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "threat_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_threat_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "mitigation_steps",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    mitigation_id = table.Column<int>(type: "INTEGER", nullable: false),
                    step_order = table.Column<int>(type: "INTEGER", nullable: false),
                    action = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    applicable_os = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    command_example = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mitigation_steps", x => x.id);
                    table.ForeignKey(
                        name: "FK_mitigation_steps_mitigation_methods_mitigation_id",
                        column: x => x.mitigation_id,
                        principalTable: "mitigation_methods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "threats",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    category_id = table.Column<int>(type: "INTEGER", nullable: false),
                    short_description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    attack_vector = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    severity = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    first_detected_year = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_threats", x => x.id);
                    table.ForeignKey(
                        name: "FK_threats_threat_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "threat_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "attack_examples",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    threat_id = table.Column<int>(type: "INTEGER", nullable: false),
                    year = table.Column<int>(type: "INTEGER", nullable: true),
                    impact_estimate = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    url_reference = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attack_examples", x => x.id);
                    table.ForeignKey(
                        name: "FK_attack_examples_threats_threat_id",
                        column: x => x.threat_id,
                        principalTable: "threats",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "threat_mitigation",
                columns: table => new
                {
                    threat_id = table.Column<int>(type: "INTEGER", nullable: false),
                    mitigation_id = table.Column<int>(type: "INTEGER", nullable: false),
                    effectiveness = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_threat_mitigation", x => new { x.threat_id, x.mitigation_id });
                    table.ForeignKey(
                        name: "FK_threat_mitigation_mitigation_methods_mitigation_id",
                        column: x => x.mitigation_id,
                        principalTable: "mitigation_methods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_threat_mitigation_threats_threat_id",
                        column: x => x.threat_id,
                        principalTable: "threats",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_attack_examples_threat_id",
                table: "attack_examples",
                column: "threat_id");

            migrationBuilder.CreateIndex(
                name: "IX_mitigation_steps_mitigation_id",
                table: "mitigation_steps",
                column: "mitigation_id");

            migrationBuilder.CreateIndex(
                name: "IX_threat_mitigation_mitigation_id",
                table: "threat_mitigation",
                column: "mitigation_id");

            migrationBuilder.CreateIndex(
                name: "IX_threats_category_id",
                table: "threats",
                column: "category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attack_examples");

            migrationBuilder.DropTable(
                name: "mitigation_steps");

            migrationBuilder.DropTable(
                name: "threat_mitigation");

            migrationBuilder.DropTable(
                name: "mitigation_methods");

            migrationBuilder.DropTable(
                name: "threats");

            migrationBuilder.DropTable(
                name: "threat_categories");
        }
    }
}
