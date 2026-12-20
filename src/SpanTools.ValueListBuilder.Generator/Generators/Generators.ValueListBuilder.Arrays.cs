using Microsoft.CodeAnalysis;
using SpanTools.Builders;
using System.Text;

namespace SpanTools
{
    internal static partial class Generators
    {
        public static string GenerateValueListBuilderArrays(ValueListBuilderOptions options)
        {
            var sb = new StringBuilder();
            var cb = new CodeBuilder(sb);
            var valueStringBuilderAccessibility = Accessibility.Internal;

            ArraysBuilder.GenerateImports(cb);
            cb.WriteLine("#nullable enable");
            cb.WriteLine();
            WriteNamespace(cb, options);
            cb.WriteLine();
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(valueStringBuilderAccessibility)} ref partial struct ValueListBuilder<T>");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                ArraysBuilder.GenerateType(cb, accessibility: Accessibility.Private);
            });
            cb.WriteLine("}");

            return sb.ToString();
        }
    }
}
