using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjetoAcademiaAPI.Infra.Migrations;

/// <inheritdoc />
public partial class _20261217140937_ExercisesSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "exercises",
            columns: new[] { "id", "is_archived", "muscle_group", "name", "observations", "user_id" },
            values: new object[,]
            {
                { 2L, false, "Chest", "Supino Reto com Halteres", null, null },
                { 3L, false, "Chest", "Supino Inclinado com Barra", null, null },
                { 4L, false, "Chest", "Supino Inclinado com Halteres", null, null },
                { 5L, false, "Chest", "Supino Declinado", null, null },
                { 6L, false, "Chest", "Supino Máquina", null, null },
                { 7L, false, "Chest", "Crucifixo", null, null },
                { 8L, false, "Chest", "Crucifixo Inclinado", null, null },
                { 9L, false, "Chest", "Crossover", null, null },
                { 10L, false, "Chest", "Voador (Peck Deck)", null, null },
                { 11L, false, "Chest", "Pullover com Halteres", null, null },
                { 12L, false, "Chest", "Flexão de Braço", null, null },
                { 13L, false, "Back", "Barra Fixa", null, null },
                { 14L, false, "Back", "Barra Fixa Supinada", null, null },
                { 15L, false, "Back", "Puxada Frontal", null, null },
                { 16L, false, "Back", "Puxada com Triângulo", null, null },
                { 17L, false, "Back", "Pull Down", null, null },
                { 18L, false, "Back", "Remada Curvada", null, null },
                { 19L, false, "Back", "Remada Serrote", null, null },
                { 20L, false, "Back", "Remada Baixa", null, null },
                { 21L, false, "Back", "Remada Cavalinho", null, null },
                { 22L, false, "Back", "Remada na Máquina", null, null },
                { 23L, false, "Back", "Levantamento Terra", null, null },
                { 24L, false, "Back", "Hiperextensão Lombar", null, null },
                { 25L, false, "Shoulders", "Desenvolvimento com Barra", null, null },
                { 26L, false, "Shoulders", "Desenvolvimento com Halteres", null, null },
                { 27L, false, "Shoulders", "Desenvolvimento na Máquina", null, null },
                { 28L, false, "Shoulders", "Desenvolvimento Arnold", null, null },
                { 29L, false, "Shoulders", "Elevação Lateral com Halteres", null, null },
                { 30L, false, "Shoulders", "Elevação Lateral na Polia", null, null },
                { 31L, false, "Shoulders", "Elevação Lateral Inclinada", null, null },
                { 32L, false, "Shoulders", "Elevação Frontal com Halteres", null, null },
                { 33L, false, "Shoulders", "Elevação Frontal com Barra", null, null },
                { 34L, false, "Shoulders", "Remada Alta com Barra", null, null },
                { 35L, false, "Shoulders", "Face Pull", null, null },
                { 36L, false, "Shoulders", "Voador Invertido", null, null },
                { 37L, false, "Shoulders", "Crucifixo Invertido com Halteres", null, null },
                { 38L, false, "Trapezius", "Encolhimento com Barra", null, null },
                { 39L, false, "Trapezius", "Encolhimento com Halteres", null, null },
                { 40L, false, "Trapezius", "Encolhimento no Smith", null, null },
                { 41L, false, "Biceps", "Rosca Direta com Barra", null, null },
                { 42L, false, "Biceps", "Rosca Direta na Polia", null, null },
                { 43L, false, "Biceps", "Rosca Alternada", null, null },
                { 44L, false, "Biceps", "Rosca Simultânea", null, null },
                { 45L, false, "Biceps", "Rosca Concentrada", null, null },
                { 46L, false, "Biceps", "Rosca Inclinada", null, null },
                { 47L, false, "Biceps", "Rosca Scott", null, null },
                { 48L, false, "Biceps", "Rosca Spider", null, null },
                { 49L, false, "Biceps", "Rosca Martelo", null, null },
                { 50L, false, "Biceps", "Rosca Martelo na Corda", null, null },
                { 51L, false, "Biceps", "Rosca Arrastada", null, null },
                { 52L, false, "Biceps", "Rosca Zottman", null, null },
                { 53L, false, "Triceps", "Tríceps Corda", null, null },
                { 54L, false, "Triceps", "Tríceps Pulley com Barra", null, null },
                { 55L, false, "Triceps", "Tríceps Invertido", null, null },
                { 56L, false, "Triceps", "Tríceps Unilateral na Polia", null, null },
                { 57L, false, "Triceps", "Tríceps Francês", null, null },
                { 58L, false, "Triceps", "Tríceps Testa", null, null },
                { 59L, false, "Triceps", "Tríceps Coice", null, null },
                { 60L, false, "Triceps", "Tríceps Banco", null, null },
                { 61L, false, "Triceps", "Supino Fechado", null, null },
                { 62L, false, "Triceps", "Paralelas", null, null },
                { 63L, false, "Triceps", "Flexão Diamante", null, null },
                { 64L, false, "Forearms", "Rosca Punho", null, null },
                { 65L, false, "Forearms", "Rosca Punho Invertida", null, null },
                { 66L, false, "Forearms", "Rosca Inversa", null, null },
                { 67L, false, "Forearms", "Rolo de Punho", null, null },
                { 68L, false, "Forearms", "Suspensão na Barra", null, null },
                { 69L, false, "Quadriceps", "Agachamento Livre", null, null },
                { 70L, false, "Quadriceps", "Agachamento Frontal", null, null },
                { 71L, false, "Quadriceps", "Agachamento no Smith", null, null },
                { 72L, false, "Quadriceps", "Agachamento Hack", null, null },
                { 73L, false, "Quadriceps", "Agachamento Goblet", null, null },
                { 74L, false, "Quadriceps", "Agachamento Búlgaro", null, null },
                { 75L, false, "Quadriceps", "Leg Press", null, null },
                { 76L, false, "Quadriceps", "Leg Press Horizontal", null, null },
                { 77L, false, "Quadriceps", "Afundo", null, null },
                { 78L, false, "Quadriceps", "Passada", null, null },
                { 79L, false, "Quadriceps", "Subida no Banco", null, null },
                { 80L, false, "Quadriceps", "Cadeira Extensora", null, null },
                { 81L, false, "Hamstrings", "Stiff", null, null },
                { 82L, false, "Hamstrings", "Levantamento Terra Romeno", null, null },
                { 83L, false, "Hamstrings", "Mesa Flexora", null, null },
                { 84L, false, "Hamstrings", "Cadeira Flexora", null, null },
                { 85L, false, "Hamstrings", "Flexora em Pé", null, null },
                { 86L, false, "Hamstrings", "Flexão Nórdica", null, null },
                { 87L, false, "Hamstrings", "Good Morning", null, null },
                { 88L, false, "Glutes", "Elevação Pélvica", null, null },
                { 89L, false, "Glutes", "Elevação Pélvica na Máquina", null, null },
                { 90L, false, "Glutes", "Extensão de Quadril na Polia", null, null },
                { 91L, false, "Glutes", "Glúteo Quatro Apoios", null, null },
                { 92L, false, "Glutes", "Cadeira Abdutora", null, null },
                { 93L, false, "Glutes", "Agachamento Sumô", null, null },
                { 94L, false, "Glutes", "Levantamento Terra Sumô", null, null },
                { 95L, false, "Adductors", "Cadeira Adutora", null, null },
                { 96L, false, "Calves", "Panturrilha em Pé na Máquina", null, null },
                { 97L, false, "Calves", "Panturrilha no Leg Press", null, null },
                { 98L, false, "Calves", "Panturrilha Sentado na Máquina", null, null },
                { 99L, false, "Calves", "Panturrilha em Pé com Barra", null, null },
                { 100L, false, "Calves", "Panturrilha Unilateral com Halter", null, null },
                { 101L, false, "Abs", "Abdominal Reto", null, null },
                { 102L, false, "Abs", "Abdominal na Polia", null, null },
                { 103L, false, "Abs", "Abdominal na Máquina", null, null },
                { 104L, false, "Abs", "Abdominal Infra nas Paralelas", null, null },
                { 105L, false, "Abs", "Abdominal Infra no Solo", null, null },
                { 106L, false, "Abs", "Elevação de Pernas na Barra Fixa", null, null },
                { 107L, false, "Abs", "Abdominal Oblíquo", null, null },
                { 108L, false, "Abs", "Abdominal Cruzado", null, null },
                { 109L, false, "Abs", "Abdominal Declinado", null, null },
                { 110L, false, "Abs", "Abdominal Remador", null, null },
                { 111L, false, "Abs", "Abdominal Tesoura", null, null },
                { 112L, false, "Abs", "Abdominal Bicicleta", null, null },
                { 113L, false, "Abs", "Prancha Abdominal", null, null },
                { 114L, false, "Abs", "Prancha Lateral", null, null },
                { 115L, false, "Abs", "Roda Abdominal", null, null },
                { 116L, false, "FullBody", "Burpee", null, null },
                { 117L, false, "FullBody", "Kettlebell Swing", null, null },
                { 118L, false, "FullBody", "Thruster", null, null },
                { 119L, false, "FullBody", "Caminhada do Fazendeiro", null, null }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 2L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 3L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 4L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 5L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 6L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 7L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 8L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 9L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 10L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 11L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 12L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 13L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 14L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 15L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 16L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 17L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 18L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 19L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 20L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 21L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 22L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 23L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 24L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 25L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 26L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 27L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 28L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 29L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 30L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 31L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 32L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 33L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 34L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 35L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 36L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 37L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 38L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 39L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 40L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 41L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 42L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 43L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 44L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 45L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 46L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 47L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 48L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 49L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 50L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 51L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 52L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 53L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 54L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 55L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 56L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 57L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 58L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 59L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 60L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 61L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 62L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 63L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 64L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 65L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 66L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 67L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 68L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 69L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 70L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 71L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 72L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 73L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 74L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 75L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 76L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 77L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 78L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 79L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 80L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 81L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 82L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 83L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 84L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 85L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 86L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 87L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 88L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 89L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 90L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 91L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 92L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 93L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 94L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 95L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 96L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 97L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 98L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 99L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 100L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 101L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 102L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 103L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 104L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 105L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 106L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 107L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 108L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 109L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 110L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 111L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 112L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 113L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 114L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 115L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 116L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 117L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 118L);

        migrationBuilder.DeleteData(
            table: "exercises",
            keyColumn: "id",
            keyValue: 119L);
    }
}
