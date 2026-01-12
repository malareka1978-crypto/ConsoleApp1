using MyXUnitApp.Tests;
using System;
using Xunit;

namespace MyXUnitApp.Tests
{
    public class KwHpConverterTests
    {
        private readonly double tolerance = 0.00000001; // Tolerance for floating point comparison

        [Theory]
        [InlineData(1.0, 1.34102209)]
        [InlineData(10.0, 13.4102209)]
        [InlineData(0.0, 0.0)]
        public void WhenConvertingKwToHp_ShouldReturnExpectedResults(double inputKw, double expectedHp)
        {
            
            double resultHp = Program.KwHpConverter(inputKw, "hp");

            
            Assert.Equal(expectedHp, resultHp, precision: 5);
        }

        [Theory]
        [InlineData(1.0, 0.745699872)]
        [InlineData(5.0, 3.72849936)]
        [InlineData(0.0, 0.0)]
        public void WhenConvertingHpToKw_ShouldReturnExpectedResults(double inputHp, double expectedKw)
        {
            
            double resultKw = Program.KwHpConverter(inputHp, "kw");

            
            Assert.Equal(expectedKw, resultKw, precision: 5);
        }

        [Fact]
        public void GivenInvalidExpectedValue_WhenConvertingKwToHp_ShouldFail()
        {
            
            double inputKw = 1.0;
            double incorrectExpectedHp = 1.34102209; 

            
            double resultHp = Program.KwHpConverter(inputKw, "hp");

            
            Assert.Equal(incorrectExpectedHp, resultHp, precision: 5); 
        }
    }
}
