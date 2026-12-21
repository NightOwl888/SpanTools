using System;

namespace SpanTools
{
    public sealed record ValueListBuilderOptions
    {
        public string? Namespace { get; set; }

        public bool IncludeAsMemory { get; set; }
    }
}
