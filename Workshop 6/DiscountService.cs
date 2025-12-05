// Delegate that accepts a price and returns discounted price
public delegate double DiscountStrategy(double price);

public class DiscountService
{
    // 20% festival discount
    public static double FestivalDiscount(double price) => price * 0.8;

    // 10% seasonal discount
    public static double SeasonalDiscount(double price) => price * 0.9;

    // No discount applied
    public static double NoDiscount(double price) => price;
}
