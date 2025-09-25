using LiskovDemo.Contracts;
using LiskovDemo.Services;

namespace LiskovDemo.App;

public sealed class PaymentDemoRunner(PaymentService service)
{
    public void Run()
    {
        var requests = new[]
        {
            new PaymentRequest { Type = "CARD",     Amount = new Money(49.90m, "EUR"), Description = "Book"   },
            new PaymentRequest { Type = "APPLEPAY", Amount = new Money( 9.99m, "USD"), Description = "Coffee" },
            new PaymentRequest { Type = "CARD",     Amount = new Money( -1.00m, "EUR"), Description = "Tea"   }, // invalid
            new PaymentRequest { Type = "KLARNA",   Amount = new Money(19.99m, "EUR"), Description = "Shoes"  }  // unsupported
        };

        foreach (var req in requests)
        {
            try
            {
                var receipt = service.Pay(req);
                Console.WriteLine($"[SUCCESS] {receipt}");
            }
            catch (PaymentException ex)
            {
                Console.WriteLine($"[PAYMENT ERROR] {req.Type}: {ex.Message}");
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"[NOT SUPPORTED] {req.Type}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UNEXPECTED ERROR] {req.Type}: {ex.Message}");
            }
        }
    }
}