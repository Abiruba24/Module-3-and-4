var calculator = new InvoiceCalculator();

try
{
    decimal total = calculator.Calculate(1500m, 2, 10m);
    Console.WriteLine($"Invoice total: {total:C}");

    // Change quantity to 0 and debug the validation path.
    decimal invalidTotal = calculator.Calculate(1500m, 0, 10m);
    Console.WriteLine(invalidTotal);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Input error: {ex.Message}");
}

public class InvoiceCalculator
{
    public decimal Calculate(decimal price, int quantity, decimal discountPercent)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        if (discountPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Discount must be 0–100.");

        decimal subtotal = price * quantity;
        decimal discount = subtotal * discountPercent / 100m;
        return subtotal - discount;
    }
}
