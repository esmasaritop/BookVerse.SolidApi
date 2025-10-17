using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System;

namespace BookVerse.SolidApi.Services.Repositories
{
    public class SqlOrderRepository : IOrderRepository
    {
        public void Save(Order order)
        {
            // Gerçekte DB yazımı burada olur. Eğitim amaçlı sadece log.
            Console.WriteLine($"[Repository] Order {order.OrderId} kaydedildi. Tutar: {order.TotalAmount}");
        }
    }
}
