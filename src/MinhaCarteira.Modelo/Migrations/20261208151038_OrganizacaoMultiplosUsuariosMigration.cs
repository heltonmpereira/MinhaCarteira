using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261208151038_OrganizacaoMultiplosUsuariosMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Usuario_OrganizacaoId",
            table: "Usuario");

        migrationBuilder.CreateIndex(
            name: "IX_Usuario_OrganizacaoId",
            table: "Usuario",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Organizacao_AdministradorId",
            table: "Organizacao",
            column: "AdministradorId");

        migrationBuilder.AddForeignKey(
            name: "FK_Organizacao_Usuario_AdministradorId",
            table: "Organizacao",
            column: "AdministradorId",
            principalTable: "Usuario",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Organizacao_Usuario_AdministradorId",
            table: "Organizacao");

        migrationBuilder.DropIndex(
            name: "IX_Usuario_OrganizacaoId",
            table: "Usuario");

        migrationBuilder.DropIndex(
            name: "IX_Organizacao_AdministradorId",
            table: "Organizacao");

        migrationBuilder.CreateIndex(
            name: "IX_Usuario_OrganizacaoId",
            table: "Usuario",
            column: "OrganizacaoId",
            unique: true);
    }
}
