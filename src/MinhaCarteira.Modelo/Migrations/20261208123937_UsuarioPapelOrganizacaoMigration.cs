using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261208123937_UsuarioPapelOrganizacaoMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "UsuarioPapel",
            type: "uuid",
            nullable: true);

        migrationBuilder.UpdateData(
            table: "UsuarioPapel",
            keyColumn: "Id",
            keyValue: new Guid("7e0a9203-f672-11ed-9ae1-0fc4e648d876"),
            column: "OrganizacaoId",
            value: new Guid("7e0a9204-f672-11ed-9ae1-0fc4e648d876"));

        migrationBuilder.UpdateData(
            table: "UsuarioPapel",
            keyColumn: "Id",
            keyValue: new Guid("7e0a9204-f672-11ed-9ae1-0fc4e648d876"),
            column: "OrganizacaoId",
            value: new Guid("7e0a9204-f672-11ed-9ae1-0fc4e648d876"));

        migrationBuilder.CreateIndex(
            name: "IX_UsuarioPapel_OrganizacaoId",
            table: "UsuarioPapel",
            column: "OrganizacaoId");

        migrationBuilder.AddForeignKey(
            name: "FK_UsuarioPapel_Organizacao_OrganizacaoId",
            table: "UsuarioPapel",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_UsuarioPapel_Organizacao_OrganizacaoId",
            table: "UsuarioPapel");

        migrationBuilder.DropIndex(
            name: "IX_UsuarioPapel_OrganizacaoId",
            table: "UsuarioPapel");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "UsuarioPapel");
    }
}
