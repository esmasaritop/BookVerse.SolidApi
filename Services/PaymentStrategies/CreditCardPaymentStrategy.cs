using System;
using BookVerse.SolidApi.Interfaces;

namespace BookVerse.SolidApi.Services.PaymentStrategies
{
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        public void ProcessPayment(decimal amount)
        {
            // Gerçek kart işlemleri burada yapılır.
            Console.WriteLine($"[Payment] {amount} TL kredi kartı ile ödendi.");
        }
    }
}
