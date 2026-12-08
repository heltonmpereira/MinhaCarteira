using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261207181340_ContaBancariaMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "ContaBancaria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "ContaBancaria",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContaBancaria_CriadoPorUsuarioId",
            table: "ContaBancaria",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ContaBancaria_OrganizacaoId",
            table: "ContaBancaria",
            column: "OrganizacaoId");

        migrationBuilder.AddForeignKey(
            name: "FK_ContaBancaria_Organizacao_OrganizacaoId",
            table: "ContaBancaria",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ContaBancaria_Usuario_CriadoPorUsuarioId",
            table: "ContaBancaria",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ContaBancaria_Organizacao_OrganizacaoId",
            table: "ContaBancaria");

        migrationBuilder.DropForeignKey(
            name: "FK_ContaBancaria_Usuario_CriadoPorUsuarioId",
            table: "ContaBancaria");

        migrationBuilder.DropIndex(
            name: "IX_ContaBancaria_CriadoPorUsuarioId",
            table: "ContaBancaria");

        migrationBuilder.DropIndex(
            name: "IX_ContaBancaria_OrganizacaoId",
            table: "ContaBancaria");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "ContaBancaria");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "ContaBancaria");
    }
}
