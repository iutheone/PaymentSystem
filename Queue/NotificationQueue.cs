

using PaymentSystem.Implementations;
using PaymentSystem.Interfaces;
using PaymentSystem.Models;


namespace PaymentSystem.Queue
{
  public class NotificationQueue
  {
    Queue<(PaymentRequest, IPaymentNotificationObserver)> _queue = new();
    private readonly object _lock = new object();
    public bool _isRunning = false;


    public void Enqueue(PaymentRequest request, IPaymentNotificationObserver observer)
    {
      lock (_lock)
      {
        _queue.Enqueue((request, observer));
        Monitor.PulseAll(_lock);
      }
    }

    public void StartWorker()
    {
      if (_isRunning)
      {
        return;
      }

      _isRunning = true;

      Task.Run(() =>
      {
        while (_isRunning)
        {
          (PaymentRequest, IPaymentNotificationObserver)? item = null;

          lock (_lock)
          {
            while (_queue.Count == 0)
            {
              Console.WriteLine("Worker thread is on hold due to empty queue");
              Monitor.Wait(_lock);
            }
            Console.WriteLine("Worker thread is pulling the data now");
            item = _queue.Dequeue();
          }

          try
          {
            item.Value.Item2.Notify(item.Value.Item1);
          }
          catch (Exception ex)
          {
            Console.WriteLine($"Notification failed:{ex.Message}");
          }
        }
      });

    }
    

    public void StopWorker()
    {
      _isRunning = false;
      lock (_lock) Monitor.PulseAll(_lock);
    }
  }
}