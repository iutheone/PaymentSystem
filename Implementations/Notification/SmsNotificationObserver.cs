
using PaymentSystem.Interfaces;
using PaymentSystem.Models;
namespace PaymentSystem.Implementations.Notification
{
  public class SmsNotificationObserver : IPaymentNotificationObserver
  {
    public void Notify(PaymentRequest request)
    {
      Thread.Sleep(300);
      Console.WriteLine($"SMS sent: Payment of {request.Amount} completed!");
    }
  }
}