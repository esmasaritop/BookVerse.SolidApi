using BookVerse.SolidApi.Models;

namespace BookVerse.SolidApi.Interfaces
{
    public interface IInvoiceGenerator
    {
        void GenerateInvoice(Order order);
    }
}
