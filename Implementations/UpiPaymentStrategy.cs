

using PaymentSystem.Interfaces;
using PaymentSystem.Models;

public class UpiPaymentStrategy : IPaymentStrategy
{
  public bool validatePaymentDetails(PaymentRequest request)
  {
    // Implement UPI validation logic here
    if (string.IsNullOrEmpty(request.upiId))
    {
      return false;
    }
    // Additional validation logic can be added here
    return true;
  }

  public void ProcessPayment(PaymentRequest request)
  {
    // Implement UPI payment processing logic here
    Console.WriteLine($"Processing UPI payment of amount: {request.Amount}");
    // Actual payment processing code would go here
  }
}