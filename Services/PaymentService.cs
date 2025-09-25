using LiskovDemo.Contracts;

namespace LiskovDemo.Services
{
    public sealed class PaymentService
    {
        private readonly IReadOnlyDictionary<string, IPaymentProcessor> _map;

        public PaymentService(IEnumerable<IPaymentProcessor> processors)
        {
            if (processors is null) throw new ArgumentNullException(nameof(processors));

            var list = processors.ToList();

            var dupes = list
                .GroupBy(p => p.SupportedType, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToArray();

            if (dupes.Length > 0)
                throw new InvalidOperationException(
                    $"Duplicate SupportedType(s): {string.Join(", ", dupes)}");

            _map = list.ToDictionary(p => p.SupportedType, p => p, StringComparer.OrdinalIgnoreCase);
        }

        public Receipt Pay(PaymentRequest req)
        {
            if (!_map.TryGetValue(req.Type, out var processor))
                throw new NotSupportedException($"No processor registered for type '{req.Type}'.");

            try
            {
                return processor.Pay(req);
            }
            catch (PaymentException) { throw; }
            catch (Exception ex)
            {
                throw new PaymentException($"Payment failed for type '{req.Type}'.", ex);
            }
        }
    }
}