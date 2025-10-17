using BookVerse.SolidApi.Models;

namespace BookVerse.SolidApi.Interfaces
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(Order order, IPaymentStrategy strategy);
    }
}
