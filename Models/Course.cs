namespace AtividadePraticaFinal.Models
{
    public abstract class Course
    {
        public int id { get; set; }
        public string name { get; set; }
        public int totalLessons { get; set; } // Total de aulas do curso

        public abstract void DisplayInfo();
    }
}