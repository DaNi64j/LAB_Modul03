// клиент без скидки
public class Regular : IDiscountStrategy
{
    public double ApplyDiscount(double amount)
    {
        return amount; // 0% скидка
    }
}