
using PaymentSystem.Interfaces;
using PaymentSystem.Models;
namespace PaymentSystem.Implementations.Notification
{
  public class MobileNotificationObserver : IPaymentNotificationObserver
  {
    public void Notify(PaymentRequest request)
    {
      Thread.Sleep(300);
       Console.WriteLine($"Mobile Notification sent: Payment of {request.Amount} completed!");
    }
  }
}