namespace AtividadePraticaFinal.Models
{
    public class Enrollment
    {
        public Student student { get; set; }
        public Course course { get; set; }
        public IPayment paymentMethod { get; set; }
        public int completedLessons { get; set; } // Aulas que ele já participou

        public double CalculateProgress()
        {
            if (course.totalLessons == 0) return 0;
            return ((double)completedLessons / course.totalLessons) * 100;
        }
    }
}