namespace LegacyRenewalApp
{
    internal class CustomerSegmentDiscountRule : IDiscountRule
    {
        public DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount)
        {
            if (customer.Segment == "Silver")
            {
                return new DiscountResult { Amount = baseAmount * 0.05m, Note = "silver discount; " };
            }
            if (customer.Segment == "Gold")
            {
                return new DiscountResult { Amount = baseAmount * 0.10m, Note = "gold discount; " };
            }
            if (customer.Segment == "Platinum")
            {
                return new DiscountResult { Amount = baseAmount * 0.15m, Note = "platinum discount; " };
            }
            if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                return new DiscountResult { Amount = baseAmount * 0.20m, Note = "education discount; " };
            }

            return new DiscountResult { Amount = 0m, Note = string.Empty };
        }
    }
}
