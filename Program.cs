// Payment System with Queue-Based Async Notifications
// Goals:
// 1.Payment processing remains fast and synchronous.
// 2.Notifications are queued and processed by a background worker.
// 3.Supports multiple observers (Email, SMS, Admin) like before.
// 4.Shows decoupling and scalable design for LLD interviews.


using PaymentSystem.Context;


Console.WriteLine("Starting Payment Processing.");
var paymentContext = new PaymentContext();
paymentContext.ExecutePayment();
Console.WriteLine("Payment Processing done.");

