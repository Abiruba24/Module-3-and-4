namespace Shop.Core;

public class PriceCalculator
{
    public decimal CalculateTotal(decimal unitPrice, int quantity)
    {
        if (unitPrice < 0 || quantity < 0)
            throw new ArgumentOutOfRangeException("Price and quantity must not be negative.");

        return unitPrice * quantity;
    }
}
