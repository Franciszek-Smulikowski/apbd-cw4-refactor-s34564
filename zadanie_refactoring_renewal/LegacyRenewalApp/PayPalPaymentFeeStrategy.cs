namespace LegacyRenewalApp
{
    public class PayPalPaymentFeeStrategy : IPaymentFeeStrategy
    {
        public FeeResult CalculateFee(decimal baseAmountForFee)
        {
            return new FeeResult
            {
                Amount = baseAmountForFee * 0.035m,
                Note = "paypal fee; "
            };
        }
    }
}
