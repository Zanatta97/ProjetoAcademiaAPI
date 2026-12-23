using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoAcademiaAPI.Infra.Migrations;

/// <inheritdoc />
public partial class _20261223141428_AddWeightTypeAndObservations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "weight_kg",
            table: "session_set",
            type: "decimal(6,2)",
            precision: 6,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(6,2)",
            oldPrecision: 6,
            oldScale: 2);

        migrationBuilder.AddColumn<string>(
            name: "observations",
            table: "session_set",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "weight",
            table: "session_set",
            type: "decimal(6,2)",
            precision: 6,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<string>(
            name: "weight_type",
            table: "session_set",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Kg");

        // EXEC: no script idempotente, a coluna nova ainda não existe quando o lote é compilado.
        migrationBuilder.Sql("EXEC(N'UPDATE session_set SET weight = weight_kg')");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "observations",
            table: "session_set");

        migrationBuilder.DropColumn(
            name: "weight",
            table: "session_set");

        migrationBuilder.DropColumn(
            name: "weight_type",
            table: "session_set");

        migrationBuilder.AlterColumn<decimal>(
            name: "weight_kg",
            table: "session_set",
            type: "decimal(6,2)",
            precision: 6,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(6,2)",
            oldPrecision: 6,
            oldScale: 2,
            oldNullable: true);
    }
}
