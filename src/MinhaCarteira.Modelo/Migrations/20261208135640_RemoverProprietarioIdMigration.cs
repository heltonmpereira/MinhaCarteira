using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261208135640_RemoverProprietarioIdMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agendamento_Usuario_ProprietarioId",
            table: "Agendamento");

        migrationBuilder.DropForeignKey(
            name: "FK_Categoria_Usuario_ProprietarioId",
            table: "Categoria");

        migrationBuilder.DropForeignKey(
            name: "FK_ConciliacaoBancaria_Usuario_ProprietarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropForeignKey(
            name: "FK_ContaBancaria_Usuario_ProprietarioId",
            table: "ContaBancaria");

        migrationBuilder.DropForeignKey(
            name: "FK_DashboardMonitor_Usuario_ProprietarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropForeignKey(
            name: "FK_ImportarArquivo_Usuario_ProprietarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentoBancario_Usuario_ProprietarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropForeignKey(
            name: "FK_Pessoa_Usuario_ProprietarioId",
            table: "Pessoa");

        migrationBuilder.DropForeignKey(
            name: "FK_RegraImportacao_Usuario_ProprietarioId",
            table: "RegraImportacao");

        migrationBuilder.DropIndex(
            name: "IX_RegraImportacao_ProprietarioId",
            table: "RegraImportacao");

        migrationBuilder.DropIndex(
            name: "IX_Pessoa_ProprietarioId",
            table: "Pessoa");

        migrationBuilder.DropIndex(
            name: "IX_MovimentoBancario_ProprietarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropIndex(
            name: "IX_ImportarArquivo_ProprietarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropIndex(
            name: "IX_DashboardMonitor_ProprietarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropIndex(
            name: "IX_ContaBancaria_ProprietarioId",
            table: "ContaBancaria");

        migrationBuilder.DropIndex(
            name: "IX_ConciliacaoBancaria_ProprietarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropIndex(
            name: "IX_Categoria_ProprietarioId",
            table: "Categoria");

        migrationBuilder.DropIndex(
            name: "IX_Agendamento_ProprietarioId",
            table: "Agendamento");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "Sonho");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "RegraImportacao");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "Pessoa");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "ContaBancaria");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "CentroClassificacao");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "Categoria");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "Arquivo");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "AporteSonho");

        migrationBuilder.DropColumn(
            name: "ProprietarioId",
            table: "Agendamento");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "Sonho",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "RegraImportacao",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "Pessoa",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "MovimentoBancario",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "ImportarArquivo",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "DashboardMonitor",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "ContaBancaria",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "ConciliacaoBancaria",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "CentroClassificacao",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "Categoria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "Arquivo",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "AporteSonho",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ProprietarioId",
            table: "Agendamento",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_RegraImportacao_ProprietarioId",
            table: "RegraImportacao",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Pessoa_ProprietarioId",
            table: "Pessoa",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentoBancario_ProprietarioId",
            table: "MovimentoBancario",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportarArquivo_ProprietarioId",
            table: "ImportarArquivo",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_DashboardMonitor_ProprietarioId",
            table: "DashboardMonitor",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ContaBancaria_ProprietarioId",
            table: "ContaBancaria",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ConciliacaoBancaria_ProprietarioId",
            table: "ConciliacaoBancaria",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Categoria_ProprietarioId",
            table: "Categoria",
            column: "ProprietarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Agendamento_ProprietarioId",
            table: "Agendamento",
            column: "ProprietarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamento_Usuario_ProprietarioId",
            table: "Agendamento",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Categoria_Usuario_ProprietarioId",
            table: "Categoria",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ConciliacaoBancaria_Usuario_ProprietarioId",
            table: "ConciliacaoBancaria",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ContaBancaria_Usuario_ProprietarioId",
            table: "ContaBancaria",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_DashboardMonitor_Usuario_ProprietarioId",
            table: "DashboardMonitor",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ImportarArquivo_Usuario_ProprietarioId",
            table: "ImportarArquivo",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentoBancario_Usuario_ProprietarioId",
            table: "MovimentoBancario",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Pessoa_Usuario_ProprietarioId",
            table: "Pessoa",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_RegraImportacao_Usuario_ProprietarioId",
            table: "RegraImportacao",
            column: "ProprietarioId",
            principalTable: "Usuario",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
