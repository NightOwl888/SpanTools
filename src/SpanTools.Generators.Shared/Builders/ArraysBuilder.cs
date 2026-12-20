using Microsoft.CodeAnalysis;

namespace SpanTools.Builders
{
    internal static class ArraysBuilder
    {
        public static void GenerateImports(CodeBuilder cb)
        {
            cb.WriteLine("using System;");
        }

        public static void GenerateType(CodeBuilder cb, Accessibility accessibility = Accessibility.Internal)
        {
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(accessibility)} static class Arrays");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// This const represents a runtime limitation, the maximum number of elements (not bytes)");
                cb.WriteLine("/// the runtime will allow in an array. There is no guarantee that an allocation under this length");
                cb.WriteLine("/// will succeed, but all attempts to allocate a larger array will fail");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("// from .NET's src/libraries/System.Private.CoreLib/src/System/Array.cs");
                cb.WriteLine("// Keep in sync with `inline SIZE_T MaxArrayLength()` from gchelpers and HashHelpers.MaxPrimeArrayLength.");
                cb.WriteLine("private const int MaxArrayLength_1 = 0x7FEFFFFF; // 2146435071");
                cb.WriteLine("private const int MaxArrayLength_2 = 0X7FFFFFC7; // 2147483591");
                cb.WriteLine();
                //cb.WriteLine("// This is the maximum prime smaller than Array.MaxLength (MaxArrayLength)");
                //cb.WriteLine("private const int MaxPrimeArrayLength_1 = 0x7FEFFFFD; // 2146435069");
                //cb.WriteLine("private const int MaxPrimeArrayLength_2 = 0x7FFFFFC3; // 2147483587");
                //cb.WriteLine();
                cb.WriteLineUnindented("#if NETSTANDARD2_0_OR_GREATER");
                cb.WriteLine("// This will detect if the property exists, and check the value to see if we should be using");
                cb.WriteLine("// the larger size that was added in .NET 6+.");
                cb.WriteLine("private static readonly bool UseMaxArrayLength_2 = LoadUseMaxArrayLength_2();");
                cb.WriteLine();
                cb.WriteLine("private static bool LoadUseMaxArrayLength_2()");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("try");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("var prop = typeof(Array).GetProperty(\"MaxLength\");");
                        cb.WriteLine("if (prop != null && prop.GetMethod != null)");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("object? value = prop.GetValue(null, null);");
                            cb.WriteLine("if (value is int intValue && intValue >= MaxArrayLength_2)");
                            cb.WriteLine("return true;");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("catch");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("// Ignore and fall back to conservative value");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("return false;");
                });
                cb.WriteLine("}");
                cb.WriteLineUnindented("#endif");
                cb.WriteLine();
                cb.WriteLine("// Keep in sync with `inline SIZE_T MaxArrayLength()` from gchelpers and HashHelpers.MaxPrimeArrayLength.");
                cb.WriteLineUnindented("#if NET6_0_OR_GREATER");
                cb.WriteLine("internal const int MaxArrayLength = MaxArrayLength_2;");
                cb.WriteLineUnindented("#elif NETSTANDARD2_0_OR_GREATER");
                cb.WriteLine("internal static readonly int MaxArrayLength = UseMaxArrayLength_2 ? MaxArrayLength_2 : MaxArrayLength_1;");
                cb.WriteLineUnindented("#else");
                cb.WriteLine("internal const int MaxArrayLength = MaxArrayLength_1;");
                cb.WriteLineUnindented("#endif");
                //cb.WriteLine();
                //cb.WriteLine("// This is the maximum prime smaller than Array.MaxLength (MaxArrayLength)");
                //cb.WriteLineUnindented("#if NET6_0_OR_GREATER");
                //cb.WriteLine("internal const int MaxPrimeArrayLength = MaxPrimeArrayLength_2;");
                //cb.WriteLineUnindented("#elif NETSTANDARD2_0_OR_GREATER");
                //cb.WriteLine("internal static readonly int MaxPrimeArrayLength = UseMaxArrayLength_2 ? MaxPrimeArrayLength_2 : MaxPrimeArrayLength_1;");
                //cb.WriteLineUnindented("#else");
                //cb.WriteLine("internal const int MaxPrimeArrayLength = MaxPrimeArrayLength_1;");
                //cb.WriteLineUnindented("#endif");
            });
            cb.WriteLine("}");
        }
    }
}
