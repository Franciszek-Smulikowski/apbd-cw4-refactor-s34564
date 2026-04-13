namespace LegacyRenewalApp
{
    internal class YearsWithCompanyDiscountRule : IDiscountRule
    {
        public DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount)
        {
            if (customer.YearsWithCompany >= 5)
            {
                return new DiscountResult { Amount = baseAmount * 0.07m, Note = "long-term loyalty discount; " };
            }
            if (customer.YearsWithCompany >= 2)
            {
                return new DiscountResult { Amount = baseAmount * 0.03m, Note = "basic loyalty discount; " };
            }

            return new DiscountResult { Amount = 0m, Note = string.Empty };
        }
    }
}
