using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261208151914_ConviteOrganizacaoMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConviteOrganizacao",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                DataExpiracao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Aceito = table.Column<bool>(type: "boolean", nullable: false),
                DataAceite = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                OrganizacaoId = table.Column<Guid>(type: "uuid", nullable: true),
                CriadoPorUsuarioId = table.Column<Guid>(type: "uuid", nullable: true),
                DataCadastro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DataAtualizacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Deletado = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConviteOrganizacao", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConviteOrganizacao_Organizacao_OrganizacaoId",
                    column: x => x.OrganizacaoId,
                    principalTable: "Organizacao",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_ConviteOrganizacao_OrganizacaoId",
            table: "ConviteOrganizacao",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_ConviteOrganizacao_Token",
            table: "ConviteOrganizacao",
            column: "Token",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ConviteOrganizacao");
    }
}
