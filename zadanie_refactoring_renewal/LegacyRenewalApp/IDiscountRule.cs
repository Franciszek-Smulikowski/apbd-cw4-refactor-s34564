namespace LegacyRenewalApp
{
    internal interface IDiscountRule
    {
        DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount);
    }
}
