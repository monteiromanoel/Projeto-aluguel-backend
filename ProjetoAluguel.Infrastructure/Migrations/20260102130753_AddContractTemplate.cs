using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoAluguel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddContractTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ContractTemplateVersionId",
                table: "Contracts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ContractTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractTemplateVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplateVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractTemplateVersions_ContractTemplates_ContractTemplate~",
                        column: x => x.ContractTemplateId,
                        principalTable: "ContractTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractTemplateVersionId",
                table: "Contracts",
                column: "ContractTemplateVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateVersions_ContractTemplateId",
                table: "ContractTemplateVersions",
                column: "ContractTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTemplateVersions_ContractTemplateVersionId",
                table: "Contracts",
                column: "ContractTemplateVersionId",
                principalTable: "ContractTemplateVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTemplateVersions_ContractTemplateVersionId",
                table: "Contracts");

            migrationBuilder.DropTable(
                name: "ContractTemplateVersions");

            migrationBuilder.DropTable(
                name: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_ContractTemplateVersionId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "ContractTemplateVersionId",
                table: "Contracts");
        }
    }
}
