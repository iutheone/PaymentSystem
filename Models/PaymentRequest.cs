using System;
using PaymentSystem.Enums;

namespace PaymentSystem.Models
{
  public class PaymentRequest
  {
    public decimal Amount { get; set; }
    //credit card fields
    public string? cardNumber { get; set; }
    public string? cardHolderName { get; set; }
    public string? expirationDate { get; set; }
    public string? cvv { get; set; }

    //Upi ID fields

    public string? upiId { get; set; }

    //internet banking fields
    public string? bankName { get; set; }
    public string? userName { get; set; }
    public string? password { get; set; }

    public StrategyType paymentType  { get; set; }
  }

}