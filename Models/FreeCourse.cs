using System;

namespace AtividadePraticaFinal.Models
{
    public class FreeCourse : Course
    {
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Curso Gratuito] {name} | Total de aulas: {totalLessons}");
        }
    }
}