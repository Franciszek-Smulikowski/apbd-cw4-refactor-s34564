namespace LegacyRenewalApp
{
    internal class SeatCountDiscountRule : IDiscountRule
    {
        public DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount)
        {
            if (request.SeatCount >= 50)
            {
                return new DiscountResult { Amount = baseAmount * 0.12m, Note = "large team discount; " };
            }
            if (request.SeatCount >= 20)
            {
                return new DiscountResult { Amount = baseAmount * 0.08m, Note = "medium team discount; " };
            }
            if (request.SeatCount >= 10)
            {
                return new DiscountResult { Amount = baseAmount * 0.04m, Note = "small team discount; " };
            }

            return new DiscountResult { Amount = 0m, Note = string.Empty };
        }
    }
}
