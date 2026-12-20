using System;

namespace SpanTools
{
    internal static partial class Generators
    {
        public static void WriteNamespace(CodeBuilder cb, ValueListBuilderOptions options)
        {
            cb.WriteLineIf(!string.IsNullOrWhiteSpace(options.Namespace) && !options.Namespace!.Equals("global::", StringComparison.OrdinalIgnoreCase), $"namespace {options.Namespace};");
        }
    }
}
