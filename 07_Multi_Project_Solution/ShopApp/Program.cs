using Shop.Core;

var calculator = new PriceCalculator();
decimal total = calculator.CalculateTotal(499.50m, 3);
Console.WriteLine($"Order total: {total:C}");
