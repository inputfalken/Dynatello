namespace Dynatello.Benchmarks.Models;

public sealed record OrderLine
{
    public required string ProductId { get; set; }
    public required int Quantity { get; set; }
    public required decimal Price { get; set; }
}
