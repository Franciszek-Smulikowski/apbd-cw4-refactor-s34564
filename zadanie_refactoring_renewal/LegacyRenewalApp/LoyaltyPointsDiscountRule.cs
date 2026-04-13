namespace LegacyRenewalApp
{
    internal class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount)
        {
            if (request.UseLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
                return new DiscountResult { Amount = pointsToUse, Note = $"loyalty points used: {pointsToUse}; " };
            }

            return new DiscountResult { Amount = 0m, Note = string.Empty };
        }
    }
}
