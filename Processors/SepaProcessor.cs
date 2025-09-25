using LiskovDemo.Contracts;

namespace LiskovDemo.Processors
{
    public sealed class SepaProcessor : ProcessorBase
    {
        public override string SupportedType => "SEPA";
        protected override string Provider => "SepaGateway";
    }
}