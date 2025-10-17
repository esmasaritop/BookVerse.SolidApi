using BookVerse.SolidApi.Models;

namespace BookVerse.SolidApi.Interfaces
{
    public interface INotificationService
    {
        void SendOrderConfirmation(Order order);
    }
}
