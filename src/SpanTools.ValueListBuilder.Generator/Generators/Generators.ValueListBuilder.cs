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

            ValueListBuilderBuilder.GenerateImports(cb);
            cb.WriteLine("#nullable enable");
            cb.WriteLine();
            WriteNamespace(cb, options);
            ValueListBuilderBuilder.GenerateType(cb);

            return sb.ToString();
        }
    }
}
