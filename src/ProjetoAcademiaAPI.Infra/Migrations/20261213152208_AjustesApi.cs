using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoAcademiaAPI.Infra.Migrations;

/// <inheritdoc />
public partial class _20261213152208_AjustesApi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "weight",
            table: "weight_entries",
            newName: "weight_kg");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "weight_kg",
            table: "weight_entries",
            newName: "weight");
    }
}
