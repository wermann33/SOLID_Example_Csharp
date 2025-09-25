namespace LiskovDemo.Contracts
{
    public interface IPaymentProcessor
    {
        string SupportedType { get; } 
        Receipt Pay(PaymentRequest req);
    }
}