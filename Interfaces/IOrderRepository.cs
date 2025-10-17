using BookVerse.SolidApi.Models;

namespace BookVerse.SolidApi.Interfaces
{
    public interface IOrderRepository
    {
        void Save(Order order);
    }
}
