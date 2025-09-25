using LiskovDemo.Contracts;

namespace LiskovDemo.Processors;

public abstract class ProcessorBase : IPaymentProcessor
{
    public abstract string SupportedType { get; }
    protected abstract string Provider { get; }

    public Receipt Pay(PaymentRequest req)
    {
        if (req.Amount.Amount <= 0)
            throw new PaymentException("Amount must be positive.");

        return new Receipt
        {
            Provider = Provider,
            TransactionId = Guid.NewGuid().ToString("N"),
            Amount = req.Amount
        };
    }
}