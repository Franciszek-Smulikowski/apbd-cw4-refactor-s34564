using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private const decimal MinimumDiscountedSubtotal = 300m;
        private const decimal MinimumInvoiceAmount = 500m;
        private const string MinimumSubtotalNote = "minimum discounted subtotal applied; ";
        private const string MinimumInvoiceNote = "minimum invoice amount applied; ";

        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IBillingGateway _billingGateway;

        private readonly DiscountCalculator _discountCalculator;
        private readonly PremiumSupportFeeCalculator _supportFeeCalculator;
        private readonly PaymentFeeStrategyFactory _paymentFeeFactory;
        private readonly ITaxRateProvider _taxRateProvider;
        private readonly RenewalInvoiceFactory _invoiceFactory;
        private readonly BillingService _billingService;

        public SubscriptionRenewalService()
            : this(new CustomerRepository(), new SubscriptionPlanRepository(), new LegacyBillingGatewayAdapter())
        {
        }

        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IBillingGateway billingGateway)
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _billingGateway = billingGateway;

            _discountCalculator = new DiscountCalculator();
            _supportFeeCalculator = new PremiumSupportFeeCalculator();
            _paymentFeeFactory = new PaymentFeeStrategyFactory();
            _taxRateProvider = new DefaultTaxRateProvider();
            _invoiceFactory = new RenewalInvoiceFactory();
            _billingService = new BillingService(_billingGateway);
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            var request = RenewalRequestValidator.ValidateAndNormalize(
                customerId, planCode, seatCount, paymentMethod, includePremiumSupport, useLoyaltyPoints);

            var customer = _customerRepository.GetById(request.CustomerId);
            var plan = _planRepository.GetByCode(request.PlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            decimal baseAmount = CalculateBaseAmount(plan, request.SeatCount);
            
            var discountResult = _discountCalculator.CalculateTotalDiscount(customer, plan, request, baseAmount);
            string notes = discountResult.Note;

            decimal subtotalAfterDiscount = baseAmount - discountResult.Amount;
            if (subtotalAfterDiscount < MinimumDiscountedSubtotal)
            {
                subtotalAfterDiscount = MinimumDiscountedSubtotal;
                notes += MinimumSubtotalNote;
            }

            var supportResult = _supportFeeCalculator.Calculate(request.IncludePremiumSupport, request.PlanCode);
            notes += supportResult.Note;

            var paymentStrategy = _paymentFeeFactory.GetStrategy(request.PaymentMethod);
            var paymentResult = paymentStrategy.CalculateFee(subtotalAfterDiscount + supportResult.Amount);
            notes += paymentResult.Note;

            decimal taxRate = _taxRateProvider.GetTaxRate(customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportResult.Amount + paymentResult.Amount;
            decimal taxAmount = taxBase * taxRate;
            
            decimal finalAmount = taxBase + taxAmount;
            if (finalAmount < MinimumInvoiceAmount)
            {
                finalAmount = MinimumInvoiceAmount;
                notes += MinimumInvoiceNote;
            }

            var invoice = _invoiceFactory.Create(
                customer,
                request.SeatCount,
                request.PlanCode,
                request.PaymentMethod,
                baseAmount,
                discountResult.Amount,
                supportResult.Amount,
                paymentResult.Amount,
                taxAmount,
                finalAmount,
                notes);

            _billingService.ProcessInvoice(invoice, customer);

            return invoice;
        }

        private decimal CalculateBaseAmount(SubscriptionPlan plan, int seatCount)
        {
            return (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
        }
    }
}
