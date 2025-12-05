// Delegate that accepts a price and returns discounted price
public delegate double DiscountStrategy(double price);

public class PriceDiscountManager
{
    public static double FestivalDiscount(double price) => price * 0.8;   // 20% off
    public static double SeasonalDiscount(double price) => price * 0.9;   // 10% off
    public static double NoDiscount(double price) => price;               // no discount

    // Method that applies a discount and returns the final price
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);
}
