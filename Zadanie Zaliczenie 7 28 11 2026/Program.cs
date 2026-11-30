using System;

namespace Zadanie_2_Zaliczenie_7_28_11_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
        }
    }
}

public class DiscountCalculator
    {
        public decimal Calculate(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Kwota nie może być ujemna.", nameof(amount));
            }

            if (amount > 200m)
            {
                return amount * 0.85m; // 15% rabatu 
            }
            else if (amount >= 100m)
            {
                return amount * 0.95m; // 5% rabatu 
            }

            return amount; // brak rabatu 
        }
    }
