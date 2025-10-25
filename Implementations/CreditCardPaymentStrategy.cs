

using PaymentSystem.Interfaces;
using PaymentSystem.Models;
namespace PaymentSystem.Implementations
{
  public class creditCardPaymentStrategy : IPaymentStrategy
  {
    public bool validatePaymentDetails(PaymentRequest request)
    {
      // Implement credit card validation logic here
      if (string.IsNullOrEmpty(request.cardNumber) ||
          string.IsNullOrEmpty(request.cardHolderName) ||
          string.IsNullOrEmpty(request.expirationDate) ||
          string.IsNullOrEmpty(request.cvv))
      {
        return false;
      }
      // Additional validation logic can be added here
      return true;
    }
    
    public void ProcessPayment(PaymentRequest request)
    {
      // Implement credit card payment processing logic here
      Console.WriteLine($"Processing credit card payment of amount: {request.Amount}");
      // Actual payment processing code would go here
    }
  }
}

