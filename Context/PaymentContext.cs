

using Microsoft.VisualBasic;
using PaymentSystem.Interfaces;
using PaymentSystem.Models;
using PaymentSystem.Factory;
using PaymentSystem.Enums;

namespace PaymentSystem.Context
{
  public class PaymentContext
  {
    PaymentRequest request1 = new PaymentRequest
    {
      Amount = 100.00m,
      cardNumber = "1234567890123456",
      cardHolderName = "John Doe",
      expirationDate = "12/25",
      cvv = "123"
    };

    PaymentRequest request2 = new PaymentRequest
    {
      Amount = 100.00m,
      upiId = "johndoe@upi"
    };


    PaymentRequest request3 = new PaymentRequest
    {
      Amount = 100.00m,

      bankName = "Bank of Examples",
      userName = "johndoe",
      password = "securepassword"
    };



    public void ExecutePayment()
    {
      IPaymentStrategy _strategy = PaymentStrategyFactory.GetPaymentStrategy(StrategyType.CreditCard);
      if (_strategy.validatePaymentDetails(request1))
      {
        _strategy.ProcessPayment(request1);
      }
      else
      {
        Console.WriteLine("Invalid payment details.");
      }

      _strategy = PaymentStrategyFactory.GetPaymentStrategy(StrategyType.UPI);
      if (_strategy.validatePaymentDetails(request2))
      {
        _strategy.ProcessPayment(request2);
      }
      else
      {
        Console.WriteLine("Invalid payment details.");
      }

      _strategy = PaymentStrategyFactory.GetPaymentStrategy(StrategyType.InternetBanking);
      if (_strategy.validatePaymentDetails(request3))
      {
        _strategy.ProcessPayment(request3);
      }
      else
      {
        Console.WriteLine("Invalid payment details.");
      }
    }
  }
}