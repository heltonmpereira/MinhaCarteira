using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCarteira.Modelo.Migrations;

/// <inheritdoc />
public partial class _20261205001941_SonhoAporteSonho : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Sonho",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                ValorAlvo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                ValorAportado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Prazo = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                Deletado = table.Column<bool>(type: "boolean", nullable: false),
                DataCriacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DataAlteracao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ProprietarioId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sonho", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AporteSonho",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SonhoId = table.Column<Guid>(type: "uuid", nullable: false),
                Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Data = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Deletado = table.Column<bool>(type: "boolean", nullable: false),
                DataCriacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DataAlteracao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ProprietarioId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AporteSonho", x => x.Id);
                table.ForeignKey(
                    name: "FK_AporteSonho_Sonho_SonhoId",
                    column: x => x.SonhoId,
                    principalTable: "Sonho",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AporteSonho_SonhoId",
            table: "AporteSonho",
            column: "SonhoId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AporteSonho");

        migrationBuilder.DropTable(
            name: "Sonho");
    }
}
