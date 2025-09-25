using LiskovDemo.Contracts;

namespace LiskovDemo.Processors
{
    public sealed class ApplePayProcessor : ProcessorBase
    {
        public override string SupportedType => "APPLEPAY";
        protected override string Provider => "ApplePayGateway";
    }
}
