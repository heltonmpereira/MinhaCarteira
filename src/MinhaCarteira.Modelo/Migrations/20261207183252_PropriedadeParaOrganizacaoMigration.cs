using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261207183252_PropriedadeParaOrganizacaoMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "Sonho",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "Sonho",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "RegraImportacao",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "RegraImportacao",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "Pessoa",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "Pessoa",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "MovimentoBancario",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "MovimentoBancario",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "ImportarArquivo",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "ImportarArquivo",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "DashboardMonitor",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "DashboardMonitor",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "ConciliacaoBancaria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "ConciliacaoBancaria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "CentroClassificacao",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "CentroClassificacao",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "Categoria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "Categoria",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "Arquivo",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "Arquivo",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "AporteSonho",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "AporteSonho",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CriadoPorUsuarioId",
            table: "Agendamento",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OrganizacaoId",
            table: "Agendamento",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sonho_CriadoPorUsuarioId",
            table: "Sonho",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Sonho_OrganizacaoId",
            table: "Sonho",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_RegraImportacao_CriadoPorUsuarioId",
            table: "RegraImportacao",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_RegraImportacao_OrganizacaoId",
            table: "RegraImportacao",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Pessoa_CriadoPorUsuarioId",
            table: "Pessoa",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Pessoa_OrganizacaoId",
            table: "Pessoa",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentoBancario_CriadoPorUsuarioId",
            table: "MovimentoBancario",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentoBancario_OrganizacaoId",
            table: "MovimentoBancario",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportarArquivo_CriadoPorUsuarioId",
            table: "ImportarArquivo",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ImportarArquivo_OrganizacaoId",
            table: "ImportarArquivo",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_DashboardMonitor_CriadoPorUsuarioId",
            table: "DashboardMonitor",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_DashboardMonitor_OrganizacaoId",
            table: "DashboardMonitor",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_ConciliacaoBancaria_CriadoPorUsuarioId",
            table: "ConciliacaoBancaria",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_ConciliacaoBancaria_OrganizacaoId",
            table: "ConciliacaoBancaria",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_CentroClassificacao_CriadoPorUsuarioId",
            table: "CentroClassificacao",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_CentroClassificacao_OrganizacaoId",
            table: "CentroClassificacao",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Categoria_CriadoPorUsuarioId",
            table: "Categoria",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Categoria_OrganizacaoId",
            table: "Categoria",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Arquivo_CriadoPorUsuarioId",
            table: "Arquivo",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Arquivo_OrganizacaoId",
            table: "Arquivo",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_AporteSonho_CriadoPorUsuarioId",
            table: "AporteSonho",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_AporteSonho_OrganizacaoId",
            table: "AporteSonho",
            column: "OrganizacaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Agendamento_CriadoPorUsuarioId",
            table: "Agendamento",
            column: "CriadoPorUsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Agendamento_OrganizacaoId",
            table: "Agendamento",
            column: "OrganizacaoId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamento_Organizacao_OrganizacaoId",
            table: "Agendamento",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamento_Usuario_CriadoPorUsuarioId",
            table: "Agendamento",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_AporteSonho_Organizacao_OrganizacaoId",
            table: "AporteSonho",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_AporteSonho_Usuario_CriadoPorUsuarioId",
            table: "AporteSonho",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Arquivo_Organizacao_OrganizacaoId",
            table: "Arquivo",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Arquivo_Usuario_CriadoPorUsuarioId",
            table: "Arquivo",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Categoria_Organizacao_OrganizacaoId",
            table: "Categoria",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Categoria_Usuario_CriadoPorUsuarioId",
            table: "Categoria",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_CentroClassificacao_Organizacao_OrganizacaoId",
            table: "CentroClassificacao",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_CentroClassificacao_Usuario_CriadoPorUsuarioId",
            table: "CentroClassificacao",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ConciliacaoBancaria_Organizacao_OrganizacaoId",
            table: "ConciliacaoBancaria",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ConciliacaoBancaria_Usuario_CriadoPorUsuarioId",
            table: "ConciliacaoBancaria",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_DashboardMonitor_Organizacao_OrganizacaoId",
            table: "DashboardMonitor",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_DashboardMonitor_Usuario_CriadoPorUsuarioId",
            table: "DashboardMonitor",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ImportarArquivo_Organizacao_OrganizacaoId",
            table: "ImportarArquivo",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ImportarArquivo_Usuario_CriadoPorUsuarioId",
            table: "ImportarArquivo",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentoBancario_Organizacao_OrganizacaoId",
            table: "MovimentoBancario",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentoBancario_Usuario_CriadoPorUsuarioId",
            table: "MovimentoBancario",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Pessoa_Organizacao_OrganizacaoId",
            table: "Pessoa",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Pessoa_Usuario_CriadoPorUsuarioId",
            table: "Pessoa",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_RegraImportacao_Organizacao_OrganizacaoId",
            table: "RegraImportacao",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_RegraImportacao_Usuario_CriadoPorUsuarioId",
            table: "RegraImportacao",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Sonho_Organizacao_OrganizacaoId",
            table: "Sonho",
            column: "OrganizacaoId",
            principalTable: "Organizacao",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Sonho_Usuario_CriadoPorUsuarioId",
            table: "Sonho",
            column: "CriadoPorUsuarioId",
            principalTable: "Usuario",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agendamento_Organizacao_OrganizacaoId",
            table: "Agendamento");

        migrationBuilder.DropForeignKey(
            name: "FK_Agendamento_Usuario_CriadoPorUsuarioId",
            table: "Agendamento");

        migrationBuilder.DropForeignKey(
            name: "FK_AporteSonho_Organizacao_OrganizacaoId",
            table: "AporteSonho");

        migrationBuilder.DropForeignKey(
            name: "FK_AporteSonho_Usuario_CriadoPorUsuarioId",
            table: "AporteSonho");

        migrationBuilder.DropForeignKey(
            name: "FK_Arquivo_Organizacao_OrganizacaoId",
            table: "Arquivo");

        migrationBuilder.DropForeignKey(
            name: "FK_Arquivo_Usuario_CriadoPorUsuarioId",
            table: "Arquivo");

        migrationBuilder.DropForeignKey(
            name: "FK_Categoria_Organizacao_OrganizacaoId",
            table: "Categoria");

        migrationBuilder.DropForeignKey(
            name: "FK_Categoria_Usuario_CriadoPorUsuarioId",
            table: "Categoria");

        migrationBuilder.DropForeignKey(
            name: "FK_CentroClassificacao_Organizacao_OrganizacaoId",
            table: "CentroClassificacao");

        migrationBuilder.DropForeignKey(
            name: "FK_CentroClassificacao_Usuario_CriadoPorUsuarioId",
            table: "CentroClassificacao");

        migrationBuilder.DropForeignKey(
            name: "FK_ConciliacaoBancaria_Organizacao_OrganizacaoId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropForeignKey(
            name: "FK_ConciliacaoBancaria_Usuario_CriadoPorUsuarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropForeignKey(
            name: "FK_DashboardMonitor_Organizacao_OrganizacaoId",
            table: "DashboardMonitor");

        migrationBuilder.DropForeignKey(
            name: "FK_DashboardMonitor_Usuario_CriadoPorUsuarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropForeignKey(
            name: "FK_ImportarArquivo_Organizacao_OrganizacaoId",
            table: "ImportarArquivo");

        migrationBuilder.DropForeignKey(
            name: "FK_ImportarArquivo_Usuario_CriadoPorUsuarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentoBancario_Organizacao_OrganizacaoId",
            table: "MovimentoBancario");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentoBancario_Usuario_CriadoPorUsuarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropForeignKey(
            name: "FK_Pessoa_Organizacao_OrganizacaoId",
            table: "Pessoa");

        migrationBuilder.DropForeignKey(
            name: "FK_Pessoa_Usuario_CriadoPorUsuarioId",
            table: "Pessoa");

        migrationBuilder.DropForeignKey(
            name: "FK_RegraImportacao_Organizacao_OrganizacaoId",
            table: "RegraImportacao");

        migrationBuilder.DropForeignKey(
            name: "FK_RegraImportacao_Usuario_CriadoPorUsuarioId",
            table: "RegraImportacao");

        migrationBuilder.DropForeignKey(
            name: "FK_Sonho_Organizacao_OrganizacaoId",
            table: "Sonho");

        migrationBuilder.DropForeignKey(
            name: "FK_Sonho_Usuario_CriadoPorUsuarioId",
            table: "Sonho");

        migrationBuilder.DropIndex(
            name: "IX_Sonho_CriadoPorUsuarioId",
            table: "Sonho");

        migrationBuilder.DropIndex(
            name: "IX_Sonho_OrganizacaoId",
            table: "Sonho");

        migrationBuilder.DropIndex(
            name: "IX_RegraImportacao_CriadoPorUsuarioId",
            table: "RegraImportacao");

        migrationBuilder.DropIndex(
            name: "IX_RegraImportacao_OrganizacaoId",
            table: "RegraImportacao");

        migrationBuilder.DropIndex(
            name: "IX_Pessoa_CriadoPorUsuarioId",
            table: "Pessoa");

        migrationBuilder.DropIndex(
            name: "IX_Pessoa_OrganizacaoId",
            table: "Pessoa");

        migrationBuilder.DropIndex(
            name: "IX_MovimentoBancario_CriadoPorUsuarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropIndex(
            name: "IX_MovimentoBancario_OrganizacaoId",
            table: "MovimentoBancario");

        migrationBuilder.DropIndex(
            name: "IX_ImportarArquivo_CriadoPorUsuarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropIndex(
            name: "IX_ImportarArquivo_OrganizacaoId",
            table: "ImportarArquivo");

        migrationBuilder.DropIndex(
            name: "IX_DashboardMonitor_CriadoPorUsuarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropIndex(
            name: "IX_DashboardMonitor_OrganizacaoId",
            table: "DashboardMonitor");

        migrationBuilder.DropIndex(
            name: "IX_ConciliacaoBancaria_CriadoPorUsuarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropIndex(
            name: "IX_ConciliacaoBancaria_OrganizacaoId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropIndex(
            name: "IX_CentroClassificacao_CriadoPorUsuarioId",
            table: "CentroClassificacao");

        migrationBuilder.DropIndex(
            name: "IX_CentroClassificacao_OrganizacaoId",
            table: "CentroClassificacao");

        migrationBuilder.DropIndex(
            name: "IX_Categoria_CriadoPorUsuarioId",
            table: "Categoria");

        migrationBuilder.DropIndex(
            name: "IX_Categoria_OrganizacaoId",
            table: "Categoria");

        migrationBuilder.DropIndex(
            name: "IX_Arquivo_CriadoPorUsuarioId",
            table: "Arquivo");

        migrationBuilder.DropIndex(
            name: "IX_Arquivo_OrganizacaoId",
            table: "Arquivo");

        migrationBuilder.DropIndex(
            name: "IX_AporteSonho_CriadoPorUsuarioId",
            table: "AporteSonho");

        migrationBuilder.DropIndex(
            name: "IX_AporteSonho_OrganizacaoId",
            table: "AporteSonho");

        migrationBuilder.DropIndex(
            name: "IX_Agendamento_CriadoPorUsuarioId",
            table: "Agendamento");

        migrationBuilder.DropIndex(
            name: "IX_Agendamento_OrganizacaoId",
            table: "Agendamento");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "Sonho");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "Sonho");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "RegraImportacao");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "RegraImportacao");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "Pessoa");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "Pessoa");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "MovimentoBancario");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "MovimentoBancario");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "ImportarArquivo");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "ImportarArquivo");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "DashboardMonitor");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "DashboardMonitor");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "ConciliacaoBancaria");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "CentroClassificacao");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "CentroClassificacao");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "Categoria");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "Categoria");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "Arquivo");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "Arquivo");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "AporteSonho");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "AporteSonho");

        migrationBuilder.DropColumn(
            name: "CriadoPorUsuarioId",
            table: "Agendamento");

        migrationBuilder.DropColumn(
            name: "OrganizacaoId",
            table: "Agendamento");
    }
}
