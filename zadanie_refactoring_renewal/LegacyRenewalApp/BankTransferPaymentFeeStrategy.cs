namespace LegacyRenewalApp
{
    public class BankTransferPaymentFeeStrategy : IPaymentFeeStrategy
    {
        public FeeResult CalculateFee(decimal baseAmountForFee)
        {
            return new FeeResult
            {
                Amount = baseAmountForFee * 0.01m,
                Note = "bank transfer fee; "
            };
        }
    }
}
