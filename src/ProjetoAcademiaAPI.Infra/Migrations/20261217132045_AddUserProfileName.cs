using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoAcademiaAPI.Infra.Migrations;

/// <inheritdoc />
public partial class _20261217132045_AddUserProfileName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "name",
            table: "user_profiles",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "name",
            table: "user_profiles");
    }
}
