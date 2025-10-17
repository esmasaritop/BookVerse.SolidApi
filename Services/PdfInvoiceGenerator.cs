using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System;

namespace BookVerse.SolidApi.Services
{
    public class PdfInvoiceGenerator : IInvoiceGenerator
    {
        public void GenerateInvoice(Order order)
        {
            Console.WriteLine($"[Invoice] Order {order.OrderId} için PDF faturası oluşturuldu.");
        }
    }
}
