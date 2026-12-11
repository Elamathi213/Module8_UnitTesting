using System;
using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator _calculator;

        public DiscountCalculatorTests()
        {
            _calculator = new DiscountCalculator();
        }

        [Fact]
        public void CalculateFinalPrice_StandardDiscount_ReturnsDiscountedPrice()
        {
            decimal originalPrice = 1000m;
            decimal discountPercentage = 10m;

            decimal result = _calculator.CalculateFinalPrice(originalPrice, discountPercentage);

            Assert.Equal(900m, result);
        }

        [Fact]
        public void CalculateFinalPrice_ZeroDiscount_ReturnsOriginalPrice()
        {
            decimal originalPrice = 500m;
            decimal discountPercentage = 0m;

            decimal result = _calculator.CalculateFinalPrice(originalPrice, discountPercentage);

            Assert.Equal(500m, result);
        }

        [Fact]
        public void CalculateFinalPrice_DiscountGreaterThan100_ThrowsArgumentException()
        {
            decimal originalPrice = 1000m;
            decimal invalidDiscount = 120m;

            var exception = Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateFinalPrice(originalPrice, invalidDiscount));

            Assert.Equal("Discount must be between 0 and 100.", exception.Message);
        }

        [Fact]
        public void CalculateFinalPrice_NegativePrice_ThrowsArgumentException()
        {
            decimal negativePrice = -100m;
            decimal discountPercentage = 10m;

            var exception = Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateFinalPrice(negativePrice, discountPercentage));

            Assert.Equal("Price cannot be negative.", exception.Message);
        }
    }
}
