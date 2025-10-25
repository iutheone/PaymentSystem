// Payment System with Queue-Based Async Notifications
// Goals:
// 1.Payment processing remains fast and synchronous.
// 2.Notifications are queued and processed by a background worker.
// 3.Supports multiple observers (Email, SMS, Admin) like before.
// 4.Shows decoupling and scalable design for LLD interviews.


using PaymentSystem.Context;
using PaymentSystem.Enums;
using PaymentSystem.Implementations.Notification;
using PaymentSystem.Models;
using PaymentSystem.Queue;


PaymentRequest request1 = new PaymentRequest{
  Amount = 100.00m,
  cardNumber = "1234567890123456",
  cardHolderName = "John Doe",
  expirationDate = "12/25",
  cvv = "123",
paymentType = StrategyType.CreditCard
};

PaymentRequest request2 = new PaymentRequest
{
  Amount = 200.00m,
  upiId = "johndoe@upi",
paymentType = StrategyType.UPI

};


PaymentRequest request3 = new PaymentRequest
{
  Amount = 200.00m,

  bankName = "Bank of Examples",
  userName = "johndoe",
  password = "securepassword",
  paymentType = StrategyType.InternetBanking
};



Console.WriteLine("Starting Payment Processing.");
var queue = new NotificationQueue();
queue.StartWorker();
var paymentContext = new PaymentContext(queue);
paymentContext.AttachObserver(new SmsNotificationObserver());
paymentContext.AttachObserver(new EmailNotificationObserver());
paymentContext.AttachObserver(new MobileNotificationObserver());
paymentContext.ProcessPayment(request1);
paymentContext.ProcessPayment(request2);
paymentContext.ProcessPayment(request3);

 // Give background worker some time
Thread.Sleep(3000);
queue.StopWorker();
        
Console.WriteLine("Payment Processing done.");

