using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace U202222275.Platform.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Napoleon");

            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dealers",
                schema: "Napoleon",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    dealer_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    representative_first_name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    representative_last_name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    contact_phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    contact_email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    company_name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    province_or_state = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    country_or_region = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_dealers", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dealers",
                schema: "Napoleon");
        }
    }
}
