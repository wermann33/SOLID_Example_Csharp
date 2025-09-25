namespace LiskovDemo.Contracts
{
    public sealed class PaymentRequest
    {
        public required string Type { get; init; }          
        public required Money Amount { get; init; }          
        public string? Description { get; init; }
    }
}