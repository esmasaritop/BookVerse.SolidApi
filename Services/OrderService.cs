using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using BookVerse.SolidApi.Services.PaymentStrategies;
using System;

namespace BookVerse.SolidApi.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly IInvoiceGenerator _invoiceGenerator;
        private readonly INotificationService _notificationService;

        public OrderService(
            IOrderRepository repository,
            IPaymentProcessor paymentProcessor,
            IInvoiceGenerator invoiceGenerator,
            INotificationService notificationService)
        {
            _repository = repository;
            _paymentProcessor = paymentProcessor;
            _invoiceGenerator = invoiceGenerator;
            _notificationService = notificationService;
        }

        public void ProcessOrder(Order order)
        {
            _repository.Save(order);

            // Payment strategy seçimi (basit switch - örnek amaçlı)
            IPaymentStrategy strategy = order.PaymentMethod switch
            {
                "CreditCard" => new CreditCardPaymentStrategy(),
                "PayPal" => new PayPalPaymentStrategy(),
                _ => throw new NotImplementedException($"Ödeme metodu '{order.PaymentMethod}' desteklenmiyor.")
            };

            _paymentProcessor.ProcessPayment(order, strategy);
            _invoiceGenerator.GenerateInvoice(order);
            _notificationService.SendOrderConfirmation(order);

            Console.WriteLine("[OrderService] Sipariş başarıyla işlendi.");
        }
    }
}
