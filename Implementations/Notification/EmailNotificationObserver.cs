
using PaymentSystem.Interfaces;
using PaymentSystem.Models;
namespace PaymentSystem.Implementations.Notification
{
  public class EmailNotificationObserver : IPaymentNotificationObserver
  {
    public void Notify(PaymentRequest request)
    {
      Thread.Sleep(300);
      Console.WriteLine($"Email sent: Payment of {request.Amount} completed!");
    }
  }
}