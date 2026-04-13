using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal class DiscountCalculator
    {
        private readonly List<IDiscountRule> _rules;

        public DiscountCalculator()
        {
            _rules = new List<IDiscountRule>
            {
                new CustomerSegmentDiscountRule(),
                new YearsWithCompanyDiscountRule(),
                new SeatCountDiscountRule(),
                new LoyaltyPointsDiscountRule()
            };
        }

        public DiscountResult CalculateTotalDiscount(Customer customer, SubscriptionPlan plan, RenewalRequest request, decimal baseAmount)
        {
            decimal totalDiscount = 0m;
            string totalNotes = string.Empty;

            foreach (var rule in _rules)
            {
                var result = rule.CalculateDiscount(customer, plan, request, baseAmount);
                totalDiscount += result.Amount;
                totalNotes += result.Note;
            }

            return new DiscountResult
            {
                Amount = totalDiscount,
                Note = totalNotes
            };
        }
    }
}
