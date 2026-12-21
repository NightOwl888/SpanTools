using Microsoft.CodeAnalysis;
using SpanTools.Builders;
using System.Text;

namespace SpanTools
{
    internal static partial class Generators
    {
        public static string GenerateValueListBuilderBufferWriter(ValueListBuilderOptions options)
        {
            var sb = new StringBuilder();
            var cb = new CodeBuilder(sb);
            var valueListBuilderAccessibility = Accessibility.Internal;
           
            ValueListBuilderBufferWriterBuilder.GenerateImports(cb);
            cb.WriteLine("#nullable enable");
            cb.WriteLine();
            WriteNamespace(cb, options);
            cb.WriteLine();
            ValueListBuilderBufferWriterBuilder.GenerateType(cb, valueListBuilderAccessibility, options.IncludeAsMemory);

            return sb.ToString();
        }
    }
}
