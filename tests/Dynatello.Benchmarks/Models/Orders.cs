namespace Dynatello.Benchmarks.Models;

internal static class Orders
{
    internal static Order Create() => new()
    {
        Id = "Order8f6c1f0e-3b0c-4a59-9a43-5f6d2c1b7e90",
        CustomerId = "Customer1d2b7a64-90f1-4c3e-8b75-c2a9e4f60d18",
        Status = "Paid",
        Total = 1149.70m,
        Created = new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc),
        Lines =
        [
            new() { ProductId = "Keyboard", Quantity = 1, Price = 899.90m },
            new() { ProductId = "Cable", Quantity = 2, Price = 74.95m },
            new() { ProductId = "Stand", Quantity = 1, Price = 99.90m },
        ],
    };
}
