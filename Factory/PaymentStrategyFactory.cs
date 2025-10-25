
using PaymentSystem.Interfaces;
using PaymentSystem.Implementations;
using PaymentSystem.Enums;

namespace PaymentSystem.Factory
{
  public class PaymentStrategyFactory
  {
    internal static IPaymentStrategy GetPaymentStrategy(StrategyType strategyType)
    {
      switch (strategyType)
      {
        case StrategyType.CreditCard:
          return new creditCardPaymentStrategy();
        case StrategyType.InternetBanking:
          return new InternetBankingPaymentStrategy();
        case StrategyType.UPI:
          return new UpiPaymentStrategy();
        default:
          throw new ArgumentException("Invalid payment strategy type");
      }
    }
  }
}