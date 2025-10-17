namespace BookVerse.SolidApi.Interfaces
{
    public interface IPaymentStrategy
    {
        void ProcessPayment(decimal amount);
    }
}
