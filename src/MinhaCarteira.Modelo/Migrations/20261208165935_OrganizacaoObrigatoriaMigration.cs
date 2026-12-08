using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261208165935_OrganizacaoObrigatoriaMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Preenche eventuais OrganizacaoId nulos com a organização do usuário administrador
        // antes de tornar a coluna obrigatória (NOT NULL).
        const string organizacaoAdminId = "7e0a9204-f672-11ed-9ae1-0fc4e648d876";

        string[] tabelas =
        [
            "Agendamento",
            "AporteSonho",
            "CentroClassificacao",
            "ConciliacaoBancaria",
            "ContaBancaria",
            "ConviteOrganizacao",
            "DashboardMonitor",
            "ImportarArquivo",
            "MovimentoBancario",
            "Pessoa",
            "RegraImportacao",
            "Sonho",
        ];

        foreach (var tabela in tabelas)
        {
            migrationBuilder.Sql(
                $"UPDATE \"{tabela}\" SET \"OrganizacaoId\" = '{organizacaoAdminId}' WHERE \"OrganizacaoId\" IS NULL;");
        }

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Sonho",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "RegraImportacao",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Pessoa",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "MovimentoBancario",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ImportarArquivo",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "DashboardMonitor",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ConviteOrganizacao",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ContaBancaria",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ConciliacaoBancaria",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "CentroClassificacao",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "AporteSonho",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Agendamento",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Sonho",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "RegraImportacao",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Pessoa",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "MovimentoBancario",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ImportarArquivo",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "DashboardMonitor",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ConviteOrganizacao",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ContaBancaria",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "ConciliacaoBancaria",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "CentroClassificacao",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "AporteSonho",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AlterColumn<Guid>(
            name: "OrganizacaoId",
            table: "Agendamento",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");
    }
}
