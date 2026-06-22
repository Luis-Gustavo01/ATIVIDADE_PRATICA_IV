using System;

namespace AtividadePraticaFinal.Models
{
    public class PaidCourse : Course
    {
        public decimal price { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Curso Pago] {name} | Preço: {price:C} | Total de aulas: {totalLessons}");
        }
    }
}