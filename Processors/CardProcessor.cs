using LiskovDemo.Contracts;

namespace LiskovDemo.Processors
{
    public sealed class CardProcessor : ProcessorBase
    {
        public override string SupportedType => "CARD";
        protected override string Provider => "CardGateway";
    }
}