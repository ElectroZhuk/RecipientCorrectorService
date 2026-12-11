using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RelationalAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExcludeAddresses",
                table: "domain_rules");

            migrationBuilder.DropColumn(
                name: "IncludeAddresses",
                table: "domain_rules");

            migrationBuilder.CreateTable(
                name: "domain_rule_addresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DomainRuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_domain_rule_addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_domain_rule_addresses_domain_rules_DomainRuleId",
                        column: x => x.DomainRuleId,
                        principalTable: "domain_rules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_domain_rule_addresses_DomainRuleId_Address_Kind",
                table: "domain_rule_addresses",
                columns: new[] { "DomainRuleId", "Address", "Kind" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "domain_rule_addresses");

            migrationBuilder.AddColumn<List<string>>(
                name: "ExcludeAddresses",
                table: "domain_rules",
                type: "jsonb",
                nullable: false);

            migrationBuilder.AddColumn<List<string>>(
                name: "IncludeAddresses",
                table: "domain_rules",
                type: "jsonb",
                nullable: false);
        }
    }
}
