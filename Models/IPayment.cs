namespace AtividadePraticaFinal.Models
{
    public interface IPayment
    {
        void ProcessPayment(decimal amount);
    }
}