namespace LegacyRenewalApp
{
    public interface IPaymentFeeStrategy
    {
        FeeResult CalculateFee(decimal baseAmountForFee);
    }
}
