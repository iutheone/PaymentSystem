

using PaymentSystem.Interfaces;
using PaymentSystem.Models;
public class InternetBankingPaymentStrategy : IPaymentStrategy
{
  public bool validatePaymentDetails(PaymentRequest request)
  {
    // Implement internet banking validation logic here
    if (string.IsNullOrEmpty(request.bankName) ||
        string.IsNullOrEmpty(request.userName) ||
        string.IsNullOrEmpty(request.password))
    {
      return false;
    }
    // Additional validation logic can be added here
    return true;
  }

  public void ProcessPayment(PaymentRequest request)
  {
    // Implement internet banking payment processing logic here
    Console.WriteLine($"Processing internet banking payment of amount: {request.Amount}");
    // Actual payment processing code would go here
  }
}