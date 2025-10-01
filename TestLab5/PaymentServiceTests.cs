using Moq;
using Xunit;
using Lab5;
using System;

namespace TestLab5
{
    public class PaymentServiceTests
    {
        [Fact]
        public void MakePayment_ShouldReturnTrue_WhenPaymentIsSuccessful()
        {
            // Arrange
            var mockGateway = new Mock<IPaymentGateway>();
            mockGateway.Setup(g => g.ProcessPayment(It.IsAny<string>(), It.IsAny<decimal>())).Returns(true);

            var service = new PaymentService(mockGateway.Object);

            // Act
            var result = service.MakePayment("12345", 100);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void MakePayment_ShouldThrowException_ForInvalidAccountNumber()
        {
            var mockGateway = new Mock<IPaymentGateway>();
            var service = new PaymentService(mockGateway.Object);

            Assert.Throws<ArgumentException>(() => service.MakePayment("", 100));
        }

        [Fact]
        public void MakePayment_ShouldThrowException_ForNonPositiveAmount()
        {
            var mockGateway = new Mock<IPaymentGateway>();
            var service = new PaymentService(mockGateway.Object);

            Assert.Throws<ArgumentException>(() => service.MakePayment("12345", 0));
            Assert.Throws<ArgumentException>(() => service.MakePayment("12345", -10));
        }

        [Fact]
        public void MakePayment_ShouldReturnFalse_WhenPaymentFails()
        {
            var mockGateway = new Mock<IPaymentGateway>();
            mockGateway.Setup(g => g.ProcessPayment(It.IsAny<string>(), It.IsAny<decimal>())).Returns(false);

            var service = new PaymentService(mockGateway.Object);
            var result = service.MakePayment("12345", 100);
            Assert.False(result);
        }
    }
}
