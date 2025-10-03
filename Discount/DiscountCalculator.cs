public class DiscountCalculator
{
    public double CalculateDiscount(IDiscountStrategy strategy, double amount)
    {
        return strategy.ApplyDiscount(amount);
    }
}

/*
var discountCalculator = new DiscountCalculator();
double orderAmount = 2000;
Console.WriteLine($"Сумма для Gold клиента: {discountCalculator.CalculateDiscount(new Gold(), orderAmount):C}");
Console.WriteLine($"Сумма для Regular клиента: {discountCalculator.CalculateDiscount(new Regular(), orderAmount):C}");
*/