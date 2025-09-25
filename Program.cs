using Microsoft.Extensions.DependencyInjection;
using LiskovDemo.Contracts;
using LiskovDemo.Processors;
using LiskovDemo.Services;
using LiskovDemo.App;              

var services = new ServiceCollection();

services.AddTransient<IPaymentProcessor, CardProcessor>();
services.AddTransient<IPaymentProcessor, SepaProcessor>();
services.AddTransient<IPaymentProcessor, CryptoProcessor>();
services.AddTransient<IPaymentProcessor, ApplePayProcessor>();

services.AddTransient<PaymentService>();
services.AddTransient<PaymentDemoRunner>();  

using var provider = services.BuildServiceProvider();

provider.GetRequiredService<PaymentDemoRunner>().Run();