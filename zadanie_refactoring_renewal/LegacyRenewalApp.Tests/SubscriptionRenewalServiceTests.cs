using System;
using LegacyRenewalApp;
using Xunit;

namespace LegacyRenewalApp.Tests
{
    public class SubscriptionRenewalServiceTests : IDisposable
    {
        private const int InactiveCustomerId = 999;
        
        public SubscriptionRenewalServiceTests()
        {
            // Seed a test inactive customer so we don't mutate existing customers.
            CustomerRepository.Database[InactiveCustomerId] = new Customer
            {
                Id = InactiveCustomerId,
                FullName = "Inactive Test Customer",
                Email = "inactive@example.com",
                Segment = "Standard",
                Country = "Poland",
                YearsWithCompany = 1,
                LoyaltyPoints = 0,
                IsActive = false
            };
        }
        
        public void Dispose()
        {
            // Clean up
            CustomerRepository.Database.Remove(InactiveCustomerId);
        }

        [Theory]
        [InlineData(0, "PRO", 10, "CARD")]
        [InlineData(-1, "PRO", 10, "CARD")]
        [InlineData(1, "", 10, "CARD")]
        [InlineData(1, null, 10, "CARD")]
        [InlineData(1, "PRO", 0, "CARD")]
        [InlineData(1, "PRO", -5, "CARD")]
        [InlineData(1, "PRO", 10, "")]
        [InlineData(1, "PRO", 10, null)]
        public void CreateRenewalInvoice_HandlesInvalidInputArgumentExceptions(
            int customerId, string planCode, int seatCount, string paymentMethod)
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                service.CreateRenewalInvoice(customerId, planCode, seatCount, paymentMethod, false, false));
        }

        [Fact]
        public void CreateRenewalInvoice_ThrowsWhenCustomerInactive()
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() =>
                service.CreateRenewalInvoice(InactiveCustomerId, "PRO", 10, "CARD", false, false));
            
            Assert.Equal("Inactive customers cannot renew subscriptions", ex.Message);
        }

        [Fact]
        public void CreateRenewalInvoice_ThrowsUponUnsupportedPaymentMethod()
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                service.CreateRenewalInvoice(1, "PRO", 10, "BITCOIN", false, false));
            
            Assert.Equal("Unsupported payment method", ex.Message);
        }

        [Fact]
        public void CreateRenewalInvoice_Scenario1_SuccessfulInvoiceCreation()
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act
            var invoice = service.CreateRenewalInvoice(
                customerId: 3,
                planCode: "PRO",
                seatCount: 18,
                paymentMethod: "CARD",
                includePremiumSupport: true,
                useLoyaltyPoints: true);

            // Assert
            Assert.NotNull(invoice);
            Assert.StartsWith($"INV-{DateTime.UtcNow:yyyyMMdd}-3-PRO", invoice.InvoiceNumber);
            Assert.Equal("John Smith", invoice.CustomerName);
            Assert.Equal("PRO", invoice.PlanCode);
            Assert.Equal("CARD", invoice.PaymentMethod);
            Assert.Equal(18, invoice.SeatCount);
            
            Assert.Equal(19404.00m, invoice.BaseAmount);
            Assert.Equal(5245.04m, invoice.DiscountAmount);
            Assert.Equal(400.00m, invoice.SupportFee);
            Assert.Equal(291.18m, invoice.PaymentFee);
            Assert.Equal(2821.53m, invoice.TaxAmount);
            Assert.Equal(17671.67m, invoice.FinalAmount);
            
            Assert.Contains("platinum discount", invoice.Notes);
            Assert.Contains("long-term loyalty discount", invoice.Notes);
            Assert.Contains("small team discount", invoice.Notes);
            Assert.Contains("loyalty points used", invoice.Notes);
            Assert.Contains("premium support included", invoice.Notes);
            Assert.Contains("card payment fee", invoice.Notes);
        }

        [Fact]
        public void CreateRenewalInvoice_Scenario2_SuccessfulInvoiceCreation()
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act
            var invoice = service.CreateRenewalInvoice(
                customerId: 4, // Education, Czech Republic
                planCode: "ENTERPRISE",
                seatCount: 55, // >= 50
                paymentMethod: "INVOICE",
                includePremiumSupport: false,
                useLoyaltyPoints: false);

            Assert.NotNull(invoice);
            Assert.StartsWith($"INV-{DateTime.UtcNow:yyyyMMdd}-4-ENTERPRISE", invoice.InvoiceNumber);
            Assert.Equal("School Lab", invoice.CustomerName);
            Assert.Equal("ENTERPRISE", invoice.PlanCode);
            Assert.Equal("INVOICE", invoice.PaymentMethod);
            Assert.Equal(55, invoice.SeatCount);

            Assert.Equal(98640.00m, invoice.BaseAmount);
            Assert.Equal(14796.00m, invoice.DiscountAmount);
            Assert.Equal(0.00m, invoice.SupportFee);
            Assert.Equal(0.00m, invoice.PaymentFee);
            Assert.Equal(17607.24m, invoice.TaxAmount);
            Assert.Equal(101451.24m, invoice.FinalAmount);

            Assert.Contains("basic loyalty discount", invoice.Notes);
            Assert.Contains("large team discount", invoice.Notes);
            Assert.Contains("invoice payment", invoice.Notes);
        }

        [Fact]
        public void CreateRenewalInvoice_Scenario3_SuccessfulInvoiceCreation()
        {
            // Arrange
            var service = new SubscriptionRenewalService();

            // Act
            var invoice = service.CreateRenewalInvoice(
                customerId: 1, // Standard, Poland
                planCode: "START",
                seatCount: 5,
                paymentMethod: "BANK_TRANSFER",
                includePremiumSupport: false,
                useLoyaltyPoints: true);

            Assert.NotNull(invoice);
            Assert.StartsWith($"INV-{DateTime.UtcNow:yyyyMMdd}-1-START", invoice.InvoiceNumber);
            Assert.Equal("Anna Kowalska", invoice.CustomerName);
            Assert.Equal("START", invoice.PlanCode);
            Assert.Equal("BANK_TRANSFER", invoice.PaymentMethod);
            Assert.Equal(5, invoice.SeatCount);

            Assert.Equal(3060.00m, invoice.BaseAmount);
            Assert.Equal(20.00m, invoice.DiscountAmount);
            Assert.Equal(0.00m, invoice.SupportFee);
            Assert.Equal(30.40m, invoice.PaymentFee);
            Assert.Equal(706.19m, invoice.TaxAmount);
            Assert.Equal(3776.59m, invoice.FinalAmount);

            Assert.Contains("loyalty points used", invoice.Notes);
            Assert.Contains("bank transfer fee", invoice.Notes);
        }
    }
}
