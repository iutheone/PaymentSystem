

using Microsoft.VisualBasic;
using PaymentSystem.Interfaces;
using PaymentSystem.Models;
using PaymentSystem.Factory;
using PaymentSystem.Enums;
using PaymentSystem.Queue;
using System.ComponentModel;

namespace PaymentSystem.Context
{
  public class PaymentContext
  {
    public readonly NotificationQueue _queue;
    private readonly List<IPaymentNotificationObserver> _observer = new();
    public PaymentContext(NotificationQueue queue)
    {
      _queue = queue;
    }

    public void AttachObserver(IPaymentNotificationObserver observer)
    {
      _observer.Add(observer);
    }

    public void ProcessPayment(PaymentRequest request)
    {
      IPaymentStrategy _strategy = PaymentStrategyFactory.GetPaymentStrategy(request.paymentType);
      if (_strategy.validatePaymentDetails(request))
      {
        Console.WriteLine("Payment Intiated____");
        _strategy.ProcessPayment(request);
        Console.WriteLine("Payment Successful____");

        foreach(var observer in _observer)
        {
          Console.WriteLine("💰 Payment successful. Queueing notifications...");
          _queue.Enqueue(request, observer);
        }

      }
      else
      {
        Console.WriteLine("Invalid payment details.");
      }
    }
  }
}