using Microsoft.CodeAnalysis;

namespace SpanTools.Builders
{
    internal static class RuntimeHelperBuilder
    {
        public static void GenerateImports(CodeBuilder cb)
        {
            cb.WriteLine("using System;");
            cb.WriteLine("using System.Collections.Generic;");
            cb.WriteLine("using System.Reflection;");
            cb.WriteLine("using System.Runtime.CompilerServices;");
        }

        public static void GenerateType(CodeBuilder cb, Accessibility accessibility = Accessibility.Internal)
        {
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(accessibility)} static class RuntimeHelper");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Returns a value that indicates whether the specified type is a reference type or");
                cb.WriteLine("/// a value type that contains references.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <typeparam name=\"T\">The type.</typeparam>");
                cb.WriteLine("/// <returns><c>true</c> if the given type is a reference type or a value type that");
                cb.WriteLine("/// contains references; otherwise, <c>false</c>.</returns>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public static bool IsReferenceOrContainsReferences<TType>()");
                cb.WriteLineUnindented("#if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("=> RuntimeHelpers.IsReferenceOrContainsReferences<TType>();");
                });
                cb.WriteLineUnindented("#else");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("=> ReferenceOrContainsReferencesHolder<TType>.Value;");
                });
                cb.WriteLineUnindented("#endif");
                cb.WriteLine();
                cb.WriteLineUnindented("#if !NET5_0_OR_GREATER && !NETSTANDARD2_1_OR_GREATER");
                cb.WriteLine("private static class ReferenceOrContainsReferencesHolder<TType>");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("public static readonly bool Value = LoadValue();");
                    cb.WriteLine();
                    cb.WriteLine("private static bool LoadValue()");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Type type = typeof(TType);");
                        cb.WriteLine();
                        cb.WriteLine("// If not a value type, it's a reference type");
                        cb.WriteLine("if (!type.IsValueType)");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("return true;");
                        });
                        cb.WriteLine();
                        cb.WriteLine("// Check if any fields in the value type are reference types or contain references");
                        cb.WriteLine("return IsReferenceOrContainsReferences(type, new HashSet<Type>());");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("private static bool IsReferenceOrContainsReferences(Type type, HashSet<Type> processedTypes)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("// If we've already processed this type for the current structure, skip it");
                        cb.WriteLine("if (!processedTypes.Add(type))");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("return false;");
                        });
                        cb.WriteLine();
                        cb.WriteLine("// If it's not a value type, it's a reference type");
                        cb.WriteLine("if (!type.IsValueType)");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("return true;");
                        });
                        cb.WriteLine();
                        cb.WriteLine("// Iterate through all fields of the type");
                        cb.WriteLine("foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("// If the field is a reference type, or contains references, return true");
                            cb.WriteLine("if (IsReferenceOrContainsReferences(field.FieldType, processedTypes))");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("return true;");
                            });
                        });
                        cb.WriteLine("}");
                        cb.WriteLine();
                        cb.WriteLine("return false;");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLineUnindented("#endif");
            });
            cb.WriteLine("}");
        }
    }
}
