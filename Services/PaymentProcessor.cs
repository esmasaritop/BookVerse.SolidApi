using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System;

namespace BookVerse.SolidApi.Services
{
    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(Order order, IPaymentStrategy strategy)
        {
            if (strategy == null) throw new ArgumentNullException(nameof(strategy));
            strategy.ProcessPayment(order.TotalAmount);
        }
    }
}
