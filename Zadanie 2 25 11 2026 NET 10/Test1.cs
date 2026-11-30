using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Zadanie_2_Zaliczenie_7_28_11_2026;

namespace Testy_zadanie_2_14_11_2026
{
    
[TestClass]
    public class DiscountCalculatorTests
    {
        [TestMethod]
        [DataRow(0.0, 0.0)]   // Kwota zerowa - brak rabatu
        [DataRow(50.0, 50.0)] // Poniezej 100 - brak rabatu
        [DataRow(99.99, 99.99)] // Watrość graniczna poniżej 100
        [DataRow(100.0, 95.0)] // Wartość graniczna 100 - rabat 5%
        [DataRow(200.0, 190.0)] // Wartość graniczna 200 - rabat 5%
        [DataRow(300.0, 255.0)] // Powyżej 200 - rabat 15%
        public void Calculate_ValidAmount_RetuernsCorrectDiscountedPrice(double amoundDouble, double expectedDouble)
        {

            //---1.ARANGE(przygotowanie)---

            var calculator = new DiscountCalculator();
            decimal amount = (decimal)amoundDouble;
            decimal expected = (decimal)expectedDouble;

            //---2.ACT(Działania)---

            decimal result = calculator.Calculate(amount);

            //---3.ASSERT(Asercja)---
            Assert.AreEqual(expected, result);

        }
        [TestMethod]
        public void Calculate_NegativeAmount_ThrowsArgumentException()
        {
            {
                // Arrange
                var calculator = new DiscountCalculator();
                // Act & Asert
                Assert.ThrowsExactly<ArgumentException>(() => calculator.Calculate(-10m));
            }
        }
        public void TestMethod1()
        {
        }
    }
}
