using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System;

namespace BookVerse.SolidApi.Services
{
    public class EmailNotificationService : INotificationService
    {
        public void SendOrderConfirmation(Order order)
        {
            var to = string.IsNullOrWhiteSpace(order.CustomerEmail) ? "customer@example.com" : order.CustomerEmail;
            Console.WriteLine($"[Notification] '{to}' adresine e-posta gönderildi: Siparişiniz alındı (OrderId={order.OrderId}).");
        }
    }
}
