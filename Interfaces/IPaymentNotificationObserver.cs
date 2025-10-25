using PaymentSystem.Models;

namespace  PaymentSystem.Interfaces
{
  public interface IPaymentNotificationObserver
  {
    void Notify(PaymentRequest request);
  }
}