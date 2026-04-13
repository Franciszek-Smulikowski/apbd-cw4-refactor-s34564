using System;

namespace LegacyRenewalApp
{
    public class PaymentFeeStrategyFactory
    {
        public IPaymentFeeStrategy GetStrategy(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod switch
            {
                "CARD" => new CardPaymentFeeStrategy(),
                "BANK_TRANSFER" => new BankTransferPaymentFeeStrategy(),
                "PAYPAL" => new PayPalPaymentFeeStrategy(),
                "INVOICE" => new InvoicePaymentFeeStrategy(),
                _ => throw new ArgumentException("Unsupported payment method")
            };
        }
    }
}
