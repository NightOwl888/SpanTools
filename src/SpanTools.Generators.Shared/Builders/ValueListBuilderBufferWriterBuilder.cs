using Microsoft.CodeAnalysis;

namespace SpanTools.Builders
{
    internal static class ValueListBuilderBufferWriterBuilder
    {
        public static void GenerateImports(CodeBuilder cb)
        {
            cb.WriteLine("using System;");
            cb.WriteLine("using System.Diagnostics;");
            cb.WriteLine("using System.Runtime.CompilerServices;");
        }

        public static void GenerateType(CodeBuilder cb, Accessibility accessibility = Accessibility.Internal, bool includeAsMemoryMethods = false)
        {
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(accessibility)} ref partial struct ValueListBuilder<T>");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                cb.WriteLine("/// <summary>Gets the amount of available space that can be written to without forcing the underlying buffer to grow.</summary>");
                cb.WriteLine("/// <value>The space available for writing without forcing the underlying buffer to grow.</value>");
                cb.WriteLine("public int FreeCapacity => _span.Length - _pos;");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Returns a <see cref=\"Span{T}\"/> to write to that is at least the requested size");
                cb.WriteLine("/// (specified by <paramref name=\"sizeHint\"/>).");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"sizeHint\">The minimum length of the returned <see cref=\"Span{T}\"/>.");
                cb.WriteLine("/// If 0, a non-empty buffer is returned.</param>");
                cb.WriteLine("/// <returns>A <see cref=\"Span{T}\"/> of at least the size <paramref name=\"sizeHint\"/>.");
                cb.WriteLine("/// If <paramref name=\"sizeHint\"/> is 0, returns a non-empty buffer.</returns>");
                cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\"><paramref name=\"sizeHint\"/> is less than zero.</exception>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// The capacity is adjusted as needed.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// This method never returns <see cref=\"Span{T}.Empty\"/>.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// The returned <see cref=\"Span{T}\"/> allows writing elements directly to the buffer of");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. This can be used for more complex and low-level business");
                cb.WriteLine("/// logic to be applied when either the number of elements is unknown or the number of separate");
                cb.WriteLine("/// operations would be prohibitively costly.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"sizeHint\"/> range checks are performed using <see cref=\"Debug.Assert(bool)\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public Span<T> GetSpan(int sizeHint = 0)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(sizeHint >= 0);");
                    cb.WriteLine();
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("int availableCapacity = _span.Length - pos;");
                    cb.WriteLine("Span<T> span = _span;");
                    cb.WriteLine();
                    cb.WriteLine("if (sizeHint == 0)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("if (availableCapacity == 0)");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("sizeHint = 1;");
                        });
                        cb.WriteLine("else");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("sizeHint = availableCapacity;");
                        });
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("if (sizeHint > availableCapacity)");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("return GetSpanWithGrow(sizeHint);");
                    });
                    cb.WriteLine();
                    cb.WriteLine("return span.Slice(pos);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private Span<T> GetSpanWithGrow(int sizeHint)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(sizeHint > 0);");
                    cb.WriteLine();
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine();
                    cb.WriteLine("// Grow requires a positive additional capacity.");
                    cb.WriteLine("Grow(sizeHint);");
                    cb.WriteLine();
                    cb.WriteLine("return _span.Slice(pos);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                if (includeAsMemoryMethods)
                {
                    cb.WriteLine("/// <summary>");
                    cb.WriteLine("/// Returns a <see cref=\"Memory{T}\"/> to write to that is at least the requested size");
                    cb.WriteLine("/// (specified by <paramref name=\"sizeHint\"/>).");
                    cb.WriteLine("/// </summary>");
                    cb.WriteLine("/// <param name=\"sizeHint\">The minimum length of the returned <see cref=\"Memory{T}\"/>.");
                    cb.WriteLine("/// If 0, a non-empty buffer is returned.</param>");
                    cb.WriteLine("/// <returns>A <see cref=\"Memory{T}\"/> of at least the size <paramref name=\"sizeHint\"/>.");
                    cb.WriteLine("/// If <paramref name=\"sizeHint\"/> is 0, returns a non-empty buffer.</returns>");
                    cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\"><paramref name=\"sizeHint\"/> is less than zero.</exception>");
                    cb.WriteLine("/// <remarks>");
                    cb.WriteLine("/// This method is only safe to use if the <see cref=\"ValueListBuilder{T}\"/> was constructed using the");
                    cb.WriteLine("/// the <see cref=\"ValueListBuilder(int)\"/> constructor that takes an initial capacity.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// The capacity is adjusted as needed.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// This method never returns <see cref=\"Memory{T}.Empty\"/>.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// The returned <see cref=\"Memory{T}\"/> allows writing elements directly to the buffer of");
                    cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. This can be used for more complex and low-level business");
                    cb.WriteLine("/// logic to be applied when either the number of elements is unknown or the number of separate");
                    cb.WriteLine("/// operations would be prohibitively costly.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// <paramref name=\"sizeHint\"/> range checks are performed using <see cref=\"Debug.Assert(bool)\"/>.");
                    cb.WriteLine("/// </remarks>");
                    cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                    cb.WriteLine("public Memory<T> GetMemory(int sizeHint = 0)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(sizeHint >= 0);");
                        cb.WriteLine("Debug.Assert(_arrayFromPool != null, \"ValueListBuilder<T> must be constructed using ValueListBuilder(int) to use as memory.\");");
                        cb.WriteLine();
                        cb.WriteLine("int pos = _pos;");
                        cb.WriteLine("int availableCapacity = _span.Length - pos;");
                        cb.WriteLine("Span<T> span = _span;");
                        cb.WriteLine();
                        cb.WriteLine("if (sizeHint == 0)");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("if (availableCapacity == 0)");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("sizeHint = 1;");
                            });
                            cb.WriteLine("else");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("sizeHint = availableCapacity;");
                            });
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("if (sizeHint > availableCapacity)");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("return GetMemoryWithGrow(sizeHint);");
                        });
                        cb.WriteLine();
                        cb.WriteLine("return new Memory<T>(_arrayFromPool, pos, _span.Length - pos);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                    cb.WriteLine("private Memory<T> GetMemoryWithGrow(int sizeHint)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(_arrayFromPool != null, \"ValueListBuilder<T> must be constructed using ValueListBuilder(int) to use as memory.\");");
                        cb.WriteLine("Debug.Assert(sizeHint > 0);");
                        cb.WriteLine();
                        cb.WriteLine("int pos = _pos;");
                        cb.WriteLine();
                        cb.WriteLine("Grow(sizeHint);");
                        cb.WriteLine();
                        cb.WriteLine("return new Memory<T>(_arrayFromPool, pos, _arrayFromPool!.Length - pos);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                }
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Notifies the <see cref=\"ValueListBuilder{T}\"/> that <paramref name=\"count\"/> items were");
                cb.WriteLine("/// written to the output <see cref=\"Span{T}\"/> of a prior call to <see cref=\"GetSpan(int)\"/>");
                cb.WriteLine("/// or <see cref=\"Memory{T}\"/> of a prior call to <see cref=\"GetMemory(int)\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"count\">The number of items written.</param>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// You must request a new buffer after calling <see cref=\"Advance(int)\"/> to continue writing more data");
                cb.WriteLine("/// and cannot write to a previously acquired buffer.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// Calling <see cref=\"Advance(int)\"/> is effectively the same operation as adding <paramref name=\"count\"/>");
                cb.WriteLine("/// to the existing <see cref=\"Length\"/>.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"count\"/> range checks are performed using <see cref=\"Debug.Assert(bool)\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Advance(int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(count >= 0);");
                    cb.WriteLine("Debug.Assert(count <= _span.Length - _pos);");
                    cb.WriteLine();
                    cb.WriteLine("_pos += count;");
                });
                cb.WriteLine("}");
            });
            cb.WriteLine("}");
        }
    }
}
