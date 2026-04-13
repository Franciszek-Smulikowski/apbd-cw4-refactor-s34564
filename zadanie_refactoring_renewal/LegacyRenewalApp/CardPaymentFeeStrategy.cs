namespace LegacyRenewalApp
{
    public class CardPaymentFeeStrategy : IPaymentFeeStrategy
    {
        public FeeResult CalculateFee(decimal baseAmountForFee)
        {
            return new FeeResult
            {
                Amount = baseAmountForFee * 0.02m,
                Note = "card payment fee; "
            };
        }
    }
}
