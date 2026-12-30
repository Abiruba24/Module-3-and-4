var orders = new List<Order>
{
    new(101, "Ruby", 2500m, "Pending"),
    new(102, "Harini", 4200m, "Confirmed"),
    new(103, "Arun", 1800m, "Delivered")
};

foreach (var order in orders)
{
    Console.WriteLine($"{order.Id} | {order.CustomerName} | {order.Amount:C} | {order.Status}");
}

public record Order(int Id, string CustomerName, decimal Amount, string Status);
