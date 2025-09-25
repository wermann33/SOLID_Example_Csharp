using LiskovDemo.Contracts;

namespace LiskovDemo.Processors
{
    public sealed class CryptoProcessor : ProcessorBase
    {
        public override string SupportedType => "CRYPTO";
        protected override string Provider => "CryptoGateway";
    }
}