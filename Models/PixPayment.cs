using System;

namespace AtividadePraticaFinal.Models
{
    public class PixPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"-> Pagamento de {amount:C} aprovado com sucesso via PIX.");
        }
    }
}