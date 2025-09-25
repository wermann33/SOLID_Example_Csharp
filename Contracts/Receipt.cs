namespace LiskovDemo.Contracts
{
    public sealed class Receipt
    {
        public required string Provider { get; init; }
        public required string TransactionId { get; init; }
        public required Money Amount { get; init; }
        public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
        public override string ToString() => $"{Provider} #{TransactionId} {Amount.Amount} {Amount.Currency} @ {Timestamp:O}";
    }
}