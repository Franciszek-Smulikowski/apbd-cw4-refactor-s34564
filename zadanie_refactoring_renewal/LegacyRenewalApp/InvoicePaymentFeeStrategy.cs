namespace LegacyRenewalApp
{
    public class InvoicePaymentFeeStrategy : IPaymentFeeStrategy
    {
        public FeeResult CalculateFee(decimal baseAmountForFee)
        {
            return new FeeResult
            {
                Amount = 0m,
                Note = "invoice payment; "
            };
        }
    }
}
