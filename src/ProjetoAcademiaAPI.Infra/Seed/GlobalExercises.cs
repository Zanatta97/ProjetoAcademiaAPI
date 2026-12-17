using ProjetoAcademiaAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Seed
{
    internal static class GlobalExercises
    {
        public static readonly object[] Data =
            [
            // Peito
            Global(1L, "Supino Reto", MuscleGroup.Chest),
            Global(2L, "Supino Reto com Halteres", MuscleGroup.Chest),
            Global(3L, "Supino Inclinado com Barra", MuscleGroup.Chest),
            Global(4L, "Supino Inclinado com Halteres", MuscleGroup.Chest),
            Global(5L, "Supino Declinado", MuscleGroup.Chest),
            Global(6L, "Supino Máquina", MuscleGroup.Chest),
            Global(7L, "Crucifixo", MuscleGroup.Chest),
            Global(8L, "Crucifixo Inclinado", MuscleGroup.Chest),
            Global(9L, "Crossover", MuscleGroup.Chest),
            Global(10L, "Voador (Peck Deck)", MuscleGroup.Chest),
            Global(11L, "Pullover com Halteres", MuscleGroup.Chest),
            Global(12L, "Flexão de Braço", MuscleGroup.Chest),

            // Costas
            Global(13L, "Barra Fixa", MuscleGroup.Back),
            Global(14L, "Barra Fixa Supinada", MuscleGroup.Back),
            Global(15L, "Puxada Frontal", MuscleGroup.Back),
            Global(16L, "Puxada com Triângulo", MuscleGroup.Back),
            Global(17L, "Pull Down", MuscleGroup.Back),
            Global(18L, "Remada Curvada", MuscleGroup.Back),
            Global(19L, "Remada Serrote", MuscleGroup.Back),
            Global(20L, "Remada Baixa", MuscleGroup.Back),
            Global(21L, "Remada Cavalinho", MuscleGroup.Back),
            Global(22L, "Remada na Máquina", MuscleGroup.Back),
            Global(23L, "Levantamento Terra", MuscleGroup.Back),
            Global(24L, "Hiperextensão Lombar", MuscleGroup.Back),

            // Ombros
            Global(25L, "Desenvolvimento com Barra", MuscleGroup.Shoulders),
            Global(26L, "Desenvolvimento com Halteres", MuscleGroup.Shoulders),
            Global(27L, "Desenvolvimento na Máquina", MuscleGroup.Shoulders),
            Global(28L, "Desenvolvimento Arnold", MuscleGroup.Shoulders),
            Global(29L, "Elevação Lateral com Halteres", MuscleGroup.Shoulders),
            Global(30L, "Elevação Lateral na Polia", MuscleGroup.Shoulders),
            Global(31L, "Elevação Lateral Inclinada", MuscleGroup.Shoulders),
            Global(32L, "Elevação Frontal com Halteres", MuscleGroup.Shoulders),
            Global(33L, "Elevação Frontal com Barra", MuscleGroup.Shoulders),
            Global(34L, "Remada Alta com Barra", MuscleGroup.Shoulders),
            Global(35L, "Face Pull", MuscleGroup.Shoulders),
            Global(36L, "Voador Invertido", MuscleGroup.Shoulders),
            Global(37L, "Crucifixo Invertido com Halteres", MuscleGroup.Shoulders),

            // Trapézio
            Global(38L, "Encolhimento com Barra", MuscleGroup.Trapezius),
            Global(39L, "Encolhimento com Halteres", MuscleGroup.Trapezius),
            Global(40L, "Encolhimento no Smith", MuscleGroup.Trapezius),

            // Bíceps
            Global(41L, "Rosca Direta com Barra", MuscleGroup.Biceps),
            Global(42L, "Rosca Direta na Polia", MuscleGroup.Biceps),
            Global(43L, "Rosca Alternada", MuscleGroup.Biceps),
            Global(44L, "Rosca Simultânea", MuscleGroup.Biceps),
            Global(45L, "Rosca Concentrada", MuscleGroup.Biceps),
            Global(46L, "Rosca Inclinada", MuscleGroup.Biceps),
            Global(47L, "Rosca Scott", MuscleGroup.Biceps),
            Global(48L, "Rosca Spider", MuscleGroup.Biceps),
            Global(49L, "Rosca Martelo", MuscleGroup.Biceps),
            Global(50L, "Rosca Martelo na Corda", MuscleGroup.Biceps),
            Global(51L, "Rosca Arrastada", MuscleGroup.Biceps),
            Global(52L, "Rosca Zottman", MuscleGroup.Biceps),

            // Tríceps
            Global(53L, "Tríceps Corda", MuscleGroup.Triceps),
            Global(54L, "Tríceps Pulley com Barra", MuscleGroup.Triceps),
            Global(55L, "Tríceps Invertido", MuscleGroup.Triceps),
            Global(56L, "Tríceps Unilateral na Polia", MuscleGroup.Triceps),
            Global(57L, "Tríceps Francês", MuscleGroup.Triceps),
            Global(58L, "Tríceps Testa", MuscleGroup.Triceps),
            Global(59L, "Tríceps Coice", MuscleGroup.Triceps),
            Global(60L, "Tríceps Banco", MuscleGroup.Triceps),
            Global(61L, "Supino Fechado", MuscleGroup.Triceps),
            Global(62L, "Paralelas", MuscleGroup.Triceps),
            Global(63L, "Flexão Diamante", MuscleGroup.Triceps),

            // Antebraço
            Global(64L, "Rosca Punho", MuscleGroup.Forearms),
            Global(65L, "Rosca Punho Invertida", MuscleGroup.Forearms),
            Global(66L, "Rosca Inversa", MuscleGroup.Forearms),
            Global(67L, "Rolo de Punho", MuscleGroup.Forearms),
            Global(68L, "Suspensão na Barra", MuscleGroup.Forearms),

            // Quadríceps
            Global(69L, "Agachamento Livre", MuscleGroup.Quadriceps),
            Global(70L, "Agachamento Frontal", MuscleGroup.Quadriceps),
            Global(71L, "Agachamento no Smith", MuscleGroup.Quadriceps),
            Global(72L, "Agachamento Hack", MuscleGroup.Quadriceps),
            Global(73L, "Agachamento Goblet", MuscleGroup.Quadriceps),
            Global(74L, "Agachamento Búlgaro", MuscleGroup.Quadriceps),
            Global(75L, "Leg Press", MuscleGroup.Quadriceps),
            Global(76L, "Leg Press Horizontal", MuscleGroup.Quadriceps),
            Global(77L, "Afundo", MuscleGroup.Quadriceps),
            Global(78L, "Passada", MuscleGroup.Quadriceps),
            Global(79L, "Subida no Banco", MuscleGroup.Quadriceps),
            Global(80L, "Cadeira Extensora", MuscleGroup.Quadriceps),

            // Posteriores de coxa
            Global(81L, "Stiff", MuscleGroup.Hamstrings),
            Global(82L, "Levantamento Terra Romeno", MuscleGroup.Hamstrings),
            Global(83L, "Mesa Flexora", MuscleGroup.Hamstrings),
            Global(84L, "Cadeira Flexora", MuscleGroup.Hamstrings),
            Global(85L, "Flexora em Pé", MuscleGroup.Hamstrings),
            Global(86L, "Flexão Nórdica", MuscleGroup.Hamstrings),
            Global(87L, "Good Morning", MuscleGroup.Hamstrings),

            // Glúteos
            Global(88L, "Elevação Pélvica", MuscleGroup.Glutes),
            Global(89L, "Elevação Pélvica na Máquina", MuscleGroup.Glutes),
            Global(90L, "Extensão de Quadril na Polia", MuscleGroup.Glutes),
            Global(91L, "Glúteo Quatro Apoios", MuscleGroup.Glutes),
            Global(92L, "Cadeira Abdutora", MuscleGroup.Glutes),
            Global(93L, "Agachamento Sumô", MuscleGroup.Glutes),
            Global(94L, "Levantamento Terra Sumô", MuscleGroup.Glutes),

            //Adutores
            Global(95L, "Cadeira Adutora", MuscleGroup.Adductors),

            // Panturrilhas
            Global(96L, "Panturrilha em Pé na Máquina", MuscleGroup.Calves),
            Global(97L, "Panturrilha no Leg Press", MuscleGroup.Calves),
            Global(98L, "Panturrilha Sentado na Máquina", MuscleGroup.Calves),
            Global(99L, "Panturrilha em Pé com Barra", MuscleGroup.Calves),
            Global(100L, "Panturrilha Unilateral com Halter", MuscleGroup.Calves),

            // Abdômen
            Global(101L, "Abdominal Reto", MuscleGroup.Abs),
            Global(102L, "Abdominal na Polia", MuscleGroup.Abs),
            Global(103L, "Abdominal na Máquina", MuscleGroup.Abs),
            Global(104L, "Abdominal Infra nas Paralelas", MuscleGroup.Abs),
            Global(105L, "Abdominal Infra no Solo", MuscleGroup.Abs),
            Global(106L, "Elevação de Pernas na Barra Fixa", MuscleGroup.Abs),
            Global(107L, "Abdominal Oblíquo", MuscleGroup.Abs),
            Global(108L, "Abdominal Cruzado", MuscleGroup.Abs),
            Global(109L, "Abdominal Declinado", MuscleGroup.Abs),
            Global(110L, "Abdominal Remador", MuscleGroup.Abs),
            Global(111L, "Abdominal Tesoura", MuscleGroup.Abs),
            Global(112L, "Abdominal Bicicleta", MuscleGroup.Abs),
            Global(113L, "Prancha Abdominal", MuscleGroup.Abs),
            Global(114L, "Prancha Lateral", MuscleGroup.Abs),
            Global(115L, "Roda Abdominal", MuscleGroup.Abs),

            // Corpo inteiro
            Global(116L, "Burpee", MuscleGroup.FullBody),
            Global(117L, "Kettlebell Swing", MuscleGroup.FullBody),
            Global(118L, "Thruster", MuscleGroup.FullBody),
            Global(119L, "Caminhada do Fazendeiro", MuscleGroup.FullBody),
            ];

        // HasData pede objeto anônimo porque a entidade tem construtor privado e setters privados.
        // O helper só tira a repetição de UserId e IsArchived, que são iguais em todo exercício global.
        private static object Global(long id, string name, MuscleGroup muscleGroup) =>
            new { Id = id, UserId = (Guid?)null, Name = name, MuscleGroup = muscleGroup, IsArchived = false };
    }
}
