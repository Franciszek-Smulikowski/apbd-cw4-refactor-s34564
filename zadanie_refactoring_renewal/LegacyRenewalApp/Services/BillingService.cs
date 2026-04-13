namespace LegacyRenewalApp
{
    public class BillingService
    {
        private readonly IBillingGateway _billingGateway;

        public BillingService(IBillingGateway billingGateway)
        {
            _billingGateway = billingGateway;
        }

        public void ProcessInvoice(RenewalInvoice invoice, Customer customer)
        {
            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {invoice.PlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                _billingGateway.SendEmail(customer.Email, subject, body);
            }
        }
    }
}
