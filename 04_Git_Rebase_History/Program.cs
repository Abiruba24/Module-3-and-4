decimal price = 1200m;
decimal discountPercent = 10m;

decimal finalPrice = price - (price * discountPercent / 100m);
Console.WriteLine($"Final price: {finalPrice:C}");
