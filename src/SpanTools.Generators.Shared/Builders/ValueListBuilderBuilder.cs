using Microsoft.CodeAnalysis;

namespace SpanTools.Builders
{
    internal static class ValueListBuilderBuilder
    {
        public static void GenerateImports(CodeBuilder cb)
        {
            cb.WriteLine("using System;");
            cb.WriteLine("using System.Buffers;");
            cb.WriteLine("using System.Diagnostics;");
            cb.WriteLine("using System.Runtime.CompilerServices;");
        }

        public static void GenerateType(CodeBuilder cb, Accessibility accessibility = Accessibility.Internal, bool includeAsMemoryMethods = false)
        {
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(accessibility)} ref partial struct ValueListBuilder<T>");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                cb.WriteLine("private Span<T> _span;");
                cb.WriteLine("private T[]? _arrayFromPool;");
                cb.WriteLine("private int _pos;");
                cb.WriteLine();
                cb.WriteLine("public ValueListBuilder(Span<T?> initialBuffer)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("_span = initialBuffer!;");
                    cb.WriteLine("_pos = 0;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("public ValueListBuilder(int capacity)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(capacity >= 0);");
                    cb.WriteLine();
                    cb.WriteLine("_arrayFromPool = ArrayPool<T>.Shared.Rent(capacity);");
                    cb.WriteLine("_span = _arrayFromPool;");
                    cb.WriteLine("_pos = 0;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("public int Capacity => _span.Length; // Required for testing, but made public for convenience");
                cb.WriteLine();
                cb.WriteLine("public int Length");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("get => _pos;");
                    cb.WriteLine("set");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(value >= 0);");
                        cb.WriteLine("Debug.Assert(value <= _span.Length);");
                        cb.WriteLine("_pos = value;");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("public ref T this[int index]");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("get");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(index < _pos);");
                        cb.WriteLine("return ref _span[index];");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Append(T item)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine();
                    cb.WriteLine("// Workaround for https://github.com/dotnet/runtime/issues/72004");
                    cb.WriteLine("Span<T> span = _span;");
                    cb.WriteLine("if ((uint)pos < (uint)span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("span[pos] = item;");
                        cb.WriteLine("_pos = pos + 1;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("else");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("AddWithResize(item);");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Append(scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("Span<T> span = _span;");
                    cb.WriteLine("if (source.Length == 1 && (uint)pos < (uint)span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("span[pos] = source[0];");
                        cb.WriteLine("_pos = pos + 1;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("else");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("AppendMultiChar(source);");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private void AppendMultiChar(scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if ((uint)(_pos + source.Length) > (uint)_span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Grow(source.Length);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("source.CopyTo(_span.Slice(_pos));");
                    cb.WriteLine("_pos += source.Length;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("public void Insert(int index, scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(index == 0, \"Implementation currently only supports index == 0\");");
                    cb.WriteLine();
                    cb.WriteLine("if ((uint)(_pos + source.Length) > (uint)_span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Grow(source.Length);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("_span.Slice(0, _pos).CopyTo(_span.Slice(source.Length));");
                    cb.WriteLine("source.CopyTo(_span);");
                    cb.WriteLine("_pos += source.Length;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public Span<T> AppendSpan(int length)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(length >= 0);");
                    cb.WriteLine();
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("Span<T> span = _span;");
                    cb.WriteLine("if ((uint)(pos + length) <= (uint)span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("_pos = pos + length;");
                        cb.WriteLine("return span.Slice(pos, length);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("else");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("return AppendSpanWithGrow(length);");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private Span<T> AppendSpanWithGrow(int length)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("Grow(length);");
                    cb.WriteLine("_pos += length;");
                    cb.WriteLine("return _span.Slice(pos, length);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("// Hide uncommon path");
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private void AddWithResize(T item)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(_pos == _span.Length);");
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("Grow(1);");
                    cb.WriteLine("_span[pos] = item;");
                    cb.WriteLine("_pos = pos + 1;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Creates a new read-only span around the contents of the builder.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <returns>The read-only span representation of the sequence.</returns>");
                cb.WriteLine("public ReadOnlySpan<T> AsSpan()");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("return _span.Slice(0, _pos);");
                });
                cb.WriteLine("}");
                cb.WriteLine();

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Creates a new read-only span around a portion of the contents of the builder starting");
                cb.WriteLine("/// from a specified position to <see cref=\"Length\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"start\">The index at which to begin this slice.</param>");
                cb.WriteLine("/// <returns>The read-only span representation of the sequence.</returns>");
                cb.WriteLine("/// <remarks><paramref name=\"start\"/> range checks are performed using <see cref=\"Debug.Assert(bool)\"/>.</remarks>");
                cb.WriteLine("public ReadOnlySpan<T> AsSpan(int start)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert((uint)start <= (uint)_pos);");
                    cb.WriteLine();
                    cb.WriteLine("return _span.Slice(start, _pos - start);");
                });
                cb.WriteLine("}");
                cb.WriteLine();

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Creates a new read-only span around a portion of the contents of the builder starting");
                cb.WriteLine("/// from a specified position for a specified number of elements.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"start\">The index at which to begin this slice.</param>");
                cb.WriteLine("/// <param name=\"length\">The desired length for the slice.</param>");
                cb.WriteLine("/// <returns>The read-only span representation of the sequence.</returns>");
                cb.WriteLine("/// <remarks><paramref name=\"start\"/> and <paramref name=\"length\"/> range checks are performed");
                cb.WriteLine("/// using <see cref=\"Debug.Assert(bool)\"/>.</remarks>");
                cb.WriteLine("public ReadOnlySpan<T> AsSpan(int start, int length)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert((uint)start <= (uint)_pos);");
                    cb.WriteLine("Debug.Assert((uint)length <= (uint)(_pos - start));");
                    cb.WriteLine();
                    cb.WriteLine("return _span.Slice(start, length);");
                });
                cb.WriteLine("}");
                cb.WriteLine();

                if (includeAsMemoryMethods)
                {
                    cb.WriteLine("/// <summary>");
                    cb.WriteLine("/// Returns a memory around the contents of the builder.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// NOTE: This can only be used if this instance is constructed using the <see cref=\"ValueListBuilder(int)\"/>");
                    cb.WriteLine("/// constructor and you ensure that the returned value goes out of scope");
                    cb.WriteLine("/// prior to calling <see cref=\"Dispose()\"/>.");
                    cb.WriteLine("/// </summary>");
                    cb.WriteLine("public ReadOnlyMemory<T> AsMemory()");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(_arrayFromPool != null, \"ValueListBuilder<T> must be constructed using ValueListBuilder(int) to use as memory.\");");
                        // We don't use the AsMemory() extension method because it is buggy when using .NET 10+ SDKs with .NET Framework.
                        cb.WriteLine("return new ReadOnlyMemory<T>(_arrayFromPool, 0, _pos);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();

                    cb.WriteLine("/// <summary>");
                    cb.WriteLine("/// Returns a memory around the contents of the builder starting");
                    cb.WriteLine("/// from a specified position to <see cref=\"Length\"/>.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// NOTE: This can only be used if this instance is constructed using the <see cref=\"ValueListBuilder(int)\"/>");
                    cb.WriteLine("/// constructor and you ensure that the returned value goes out of scope");
                    cb.WriteLine("/// prior to calling <see cref=\"Dispose()\"/>.");
                    cb.WriteLine("/// </summary>");
                    cb.WriteLine("public ReadOnlyMemory<T> AsMemory(int start)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(_arrayFromPool != null, \"ValueListBuilder<T> must be constructed using ValueListBuilder(int) to use as memory.\");");
                        // We don't use the AsMemory() extension method because it is buggy when using .NET 10+ SDKs with .NET Framework.
                        cb.WriteLine("return new ReadOnlyMemory<T>(_arrayFromPool, start, _pos - start);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();

                    cb.WriteLine("/// <summary>");
                    cb.WriteLine("/// Returns a memory around the contents of the builder starting");
                    cb.WriteLine("/// from a specified position for a specified number of elements.");
                    cb.WriteLine("/// <para/>");
                    cb.WriteLine("/// NOTE: This can only be used if this instance is constructed using the <see cref=\"ValueListBuilder(int)\"/>");
                    cb.WriteLine("/// constructor and you ensure that the returned value goes out of scope");
                    cb.WriteLine("/// prior to calling <see cref=\"Dispose()\"/>.");
                    cb.WriteLine("/// </summary>");
                    cb.WriteLine("public ReadOnlyMemory<T> AsMemory(int start, int length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Debug.Assert(_arrayFromPool != null, \"ValueListBuilder<T> must be constructed using ValueListBuilder(int) to use as memory.\");");
                        // We don't use the AsMemory() extension method because it is buggy when using .NET 10+ SDKs with .NET Framework.
                        cb.WriteLine("return new ReadOnlyMemory<T>(_arrayFromPool, start, length);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                }

                cb.WriteLine("public bool TryCopyTo(Span<T> destination, out int itemsWritten)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (_span.Slice(0, _pos).TryCopyTo(destination))");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("itemsWritten = _pos;");
                        cb.WriteLine("return true;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("itemsWritten = 0;");
                    cb.WriteLine("return false;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("public bool Reverse() // SpanTools: Added to allow for reversing the list");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (_pos <= 1)");
                    cb.WriteLine("return false;");
                    cb.WriteLine("_span.Slice(0, _pos).Reverse();");
                    cb.WriteLine("return true;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Dispose()");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("T[]? toReturn = _arrayFromPool;");
                    cb.WriteLine();
                    cb.WriteLine("this = default;");
                    cb.WriteLine();
                    cb.WriteLine("if (toReturn != null)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("if (RuntimeHelper.IsReferenceOrContainsReferences<T>())");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            //cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn, pos);");
                            cb.WriteLine("// clear only up to the current position, since that's all that was used");
                            cb.WriteLine("toReturn.AsSpan(0, pos).Clear();");
                            cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn);");
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("else");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn);");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Resize the internal buffer either by doubling current buffer size or");
                cb.WriteLine("/// by adding <paramref name=\"additionalCapacityBeyondPos\"/> to");
                cb.WriteLine("/// <see cref=\"_pos\"/> whichever is greater.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"additionalCapacityBeyondPos\">");
                cb.WriteLine("/// Number of chars requested beyond current position.");
                cb.WriteLine("/// </param>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// Note that consuming implementations depend on the list only growing if it's absolutely");
                cb.WriteLine("/// required.  If the list is already large enough to hold the additional items be added,");
                cb.WriteLine("/// it must not grow. The list is used in a number of places where the reference is checked");
                cb.WriteLine("/// and it's expected to match the initial reference provided to the constructor if that");
                cb.WriteLine("/// span was sufficiently large.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("private void Grow(int additionalCapacityBeyondPos)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(additionalCapacityBeyondPos > 0);");
                    cb.WriteLine("Debug.Assert(_pos > _span.Length - additionalCapacityBeyondPos, \"Grow called incorrectly, no resize is needed.\");");
                    cb.WriteLine();
                    cb.WriteLine("// Double the size of the span.  If it's currently empty, default to size 4,");
                    cb.WriteLine("// although it'll be increased in Rent to the pool's minimum bucket size.");
                    cb.WriteLine("int nextCapacity = Math.Max(_span.Length != 0 ? _span.Length * 2 : 4, _pos + additionalCapacityBeyondPos);");
                    cb.WriteLine();
                    cb.WriteLine("// If the computed doubled capacity exceeds the possible length of an array, then we");
                    cb.WriteLine("// want to downgrade to either the maximum array length if that's large enough to hold");
                    cb.WriteLine("// an additional item, or the current length + 1 if it's larger than the max length, in");
                    cb.WriteLine("// which case it'll result in an OOM when calling Rent below.  In the exceedingly rare");
                    cb.WriteLine("// case where _span.Length is already int.MaxValue (in which case it couldn't be a managed");
                    cb.WriteLine("// array), just use that same value again and let it OOM in Rent as well.");
                    cb.WriteLine("if ((uint)nextCapacity > Arrays.MaxArrayLength)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("nextCapacity = Math.Max(Math.Max(_span.Length + 1, Arrays.MaxArrayLength), _span.Length);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("T[] array = ArrayPool<T>.Shared.Rent(nextCapacity);");
                    cb.WriteLine("_span.CopyTo(array);");
                    cb.WriteLine();
                    cb.WriteLine("T[]? toReturn = _arrayFromPool;");
                    cb.WriteLine("_span = _arrayFromPool = array;");
                    cb.WriteLine("if (toReturn != null)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("if (RuntimeHelper.IsReferenceOrContainsReferences<T>())");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            //cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn, _pos);");
                            cb.WriteLine("// clear only up to the current position, since that's all that was used");
                            cb.WriteLine("toReturn.AsSpan(0, _pos).Clear();");
                            cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn);");
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("else");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("ArrayPool<T>.Shared.Return(toReturn);");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
            });
            cb.WriteLine("}");
        }
    }
}
