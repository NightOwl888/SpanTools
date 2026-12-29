using Microsoft.CodeAnalysis;
using SpanTools.Builders;
using System.Text;

namespace SpanTools
{
    internal static partial class Generators
    {
        public static string GenerateValueListBuilder(ValueListBuilderOptions options)
        {
            var sb = new StringBuilder();
            var cb = new CodeBuilder(sb);
            var valueListBuilderAccessibility = Accessibility.Internal;

            ValueListBuilderBuilder.GenerateImports(cb, options.IncludesJ2N_2_2_Or_Greater);
            cb.WriteLine("#nullable enable");
            cb.WriteLine();
            WriteNamespace(cb, options);
            cb.WriteLine();
            ValueListBuilderBuilder.GenerateType(cb, valueListBuilderAccessibility, options.IncludeAsMemory, options.IncludesJ2N_2_2_Or_Greater);

            return sb.ToString();
        }
    }
}
