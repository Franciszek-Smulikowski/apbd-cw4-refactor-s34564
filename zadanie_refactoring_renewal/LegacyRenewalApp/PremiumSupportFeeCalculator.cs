namespace LegacyRenewalApp
{
    public class PremiumSupportFeeCalculator
    {
        public FeeResult Calculate(bool includePremiumSupport, string normalizedPlanCode)
        {
            if (!includePremiumSupport)
            {
                return new FeeResult { Amount = 0m, Note = string.Empty };
            }

            decimal supportFee = 0m;
            if (normalizedPlanCode == "START")
            {
                supportFee = 250m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            return new FeeResult { Amount = supportFee, Note = "premium support included; " };
        }
    }
}
