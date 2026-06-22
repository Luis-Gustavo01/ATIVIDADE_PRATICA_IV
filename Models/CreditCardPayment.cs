using System;

namespace AtividadePraticaFinal.Models
{
    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"-> Pagamento de {amount:C} processado e aprovado via CARTÃO DE CRÉDITO.");
        }
    }
}