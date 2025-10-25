using PaymentSystem.Models;

namespace PaymentSystem.Interfaces
{
  interface IPaymentStrategy
  {
    public bool validatePaymentDetails(PaymentRequest request);
    public void ProcessPayment(PaymentRequest request);
  }

}