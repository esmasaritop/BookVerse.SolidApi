using System;
using BookVerse.SolidApi.Interfaces;

namespace BookVerse.SolidApi.Services.PaymentStrategies
{
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        public void ProcessPayment(decimal amount)
        {
            // Gerçek PayPal entegrasyonu burada yapılır.
            Console.WriteLine($"[Payment] {amount} TL PayPal ile ödendi.");
        }
    }
}
