using Humanizer;

int pendingOrders = 3;
Console.WriteLine($"You have {pendingOrders.ToWords()} pending orders.");
Console.WriteLine(DateTime.UtcNow.AddDays(2).Humanize());
