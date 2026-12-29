using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;

namespace SpanTools.Builders
{
    internal static class ValueListBuilderBuilder
    {
        public static void GenerateImports(CodeBuilder cb, bool includesJ2N_2_2_Or_Greater = false)
        {
            //cb.WriteLineIf(includesJ2N_2_2_Or_Greater, "using J2N.Runtime.InteropServices;");
            cb.WriteLine("using System;");
            cb.WriteLine("using System.Buffers;");
            cb.WriteLine("using System.Collections.Generic;");
            cb.WriteLine("using System.ComponentModel;");
            cb.WriteLine("using System.Diagnostics;");
            cb.WriteLine("using System.Runtime.CompilerServices;");
            //cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
            //cb.WriteLine("using System.Runtime.InteropServices;");
            //cb.WriteLineUnindented("#endif");
            cb.WriteLineIf(includesJ2N_2_2_Or_Greater, "using JCG = J2N.Collections.Generic;");
        }

        public static void GenerateType(CodeBuilder cb, Accessibility accessibility = Accessibility.Internal, bool includeAsMemoryMethods = false, bool includesJ2N_2_2_Or_Greater = false)
        {
            cb.WriteLine("/// <summary>");
            cb.WriteLine("/// Represents a mutable set of elements and provides access to the underlying memory.");
            cb.WriteLine("/// </summary>");
            cb.WriteLine("/// <typeparam name=\"T\">The type of element.</typeparam>");
            cb.WriteLine("/// <remarks>");
            cb.WriteLine("/// This is a ref struct that allocates on the stack and is intended primarily for advanced");
            cb.WriteLine("/// list building logic where it doesn't make sense to allocate a <see cref=\"System.Collections.Generic.List{T}\"/>");
            cb.WriteLine("/// instance.");
            cb.WriteLine("/// <para/>");
            cb.WriteLine("/// The primary advantage of <see cref=\"ValueListBuilder{T}\"/> over <see cref=\"System.Collections.Generic.List{T}\"/>");
            cb.WriteLine("/// is that it can be initialized from the stack, which eliminates the cost of garbage collection. When that stack");
            cb.WriteLine("/// allocation overflows, it automatically switches to use the shared <see cref=\"ArrayPool{T}\"/>. A typical stack");
            cb.WriteLine("/// allocation can be performed like:");
            cb.WriteLine("/// <code>");
            cb.WriteLine("/// using ValueListBuilder&lt;int&gt; list = new ValueListBuilder&lt;int&gt;(stackalloc int[32]);");
            cb.WriteLine("/// </code>");
            cb.WriteLine("/// Note that in cases where the stack overflows, calling <see cref=\"Dispose()\"/> is required to return the memory");
            cb.WriteLine("/// to the array pool. As a best practice, we recommend always ensuring that it is called.");
            cb.WriteLine("/// <para/>");
            cb.WriteLine("/// Since it uses a contiguous block of memory, the underlying memory of <see cref=\"ValueListBuilder{T}\"/> can");
            cb.WriteLine("/// be passed directly into methods that accept <see cref=\"ReadOnlySpan{T}\"/> by using the <see cref=\"AsSpan()\"/>");
            cb.WriteLine("/// method or one of its overloads.");
            cb.WriteLine("/// <code>");
            cb.WriteLine("/// using ValueListBuilder&lt;int&gt; list = new ValueListBuilder&lt;int&gt;(stackalloc int[32]);");
            cb.WriteLine("/// list.Append(1);");
            cb.WriteLine("/// list.Append(2);");
            cb.WriteLine("/// list.Append(3);");
            cb.WriteLine("/// int index = list.AsSpan().IndexOf(3);");
            cb.WriteLine("/// if (index > -1)");
            cb.WriteLine("///     Console.WriteLine($\"The index of 3 is {index}.\");");
            cb.WriteLine("/// else");
            cb.WriteLine("///     Console.WriteLine(\"3 was not found in the list.\");");
            cb.WriteLine("/// </code>");
            cb.WriteLine("/// </remarks>");
            cb.WriteLine($"{AccessibilityHelper.FormatAccessibility(accessibility)} ref partial struct ValueListBuilder<T>");
            cb.WriteLine("{");
            cb.IndentBlock(() =>
            {
                cb.WriteLine("private Span<T> _span;");
                cb.WriteLine("private T[]? _arrayFromPool;");
                cb.WriteLine("private int _pos;");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Initializes a new instance of the <see cref=\"ValueListBuilder{T}\"/> ref struct.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"initialBuffer\">The initial contents of this builder. Typically this is a new block of memory from the stack.</param>");
                cb.WriteLine("/// <remarks>If the <paramref name=\"initialBuffer\"/> overflows, a new allocation will occur from the shared <see cref=\"ArrayPool{T}\"/>");
                cb.WriteLine("/// which will make <paramref name=\"initialBuffer\"/> stale.</remarks>");
                cb.WriteLine("public ValueListBuilder(Span<T?> initialBuffer)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("_span = initialBuffer!;");
                    cb.WriteLine("_pos = 0;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Initializes a new instance of the <see cref=\"ValueListBuilder{T}\"/> ref struct.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"capacity\">The initial capacity of this builder.</param>");
                cb.WriteLine("/// <remarks>This constructor always allocates from the shared <see cref=\"ArrayPool{T}\"/>.</remarks>");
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
                cb.WriteLine("// For compatibility with the BCL version");
                cb.WriteLine("[EditorBrowsable(EditorBrowsableState.Never)]");
                cb.WriteLine("public int Length");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("get => _pos;");
                    cb.WriteLine("set => Count = value;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Gets or sets the length of this instance.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <value>The length of this instance.</value>");
                cb.WriteLine("public int Count");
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
                        cb.WriteLine("// Release any reference tpes so they can go out of scope");
                        cb.WriteLine("if (value < _pos && RuntimeHelper.IsReferenceOrContainsReferences<T>())");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("_span.Slice(value, _pos - value).Clear();");
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("_pos = value;");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Gets the maximum number of elements that can be contained in the memory allocated by the current instance.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <value>The maximum number of elements that can be contained in the memory allocated by the current instance.</value>");
                cb.WriteLine("public int Capacity => _span.Length;");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Gets or sets the element at the specified element position in this instance.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"index\">The position of the element.</param>");
                cb.WriteLine("/// <returns>The element at position <paramref name=\"index\"/>.</returns>");
                cb.WriteLine("/// <exception cref=\"IndexOutOfRangeException\"><paramref name=\"index\"/> is outside the bounds");
                cb.WriteLine("/// of this instance while getting an element.</exception>");
                cb.WriteLine("/// <remarks><paramref name=\"index\"/> range checks are performed using <see cref=\"Debug.Assert(bool)\"/>.</remarks>");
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
                cb.WriteLine("// For compatibility with the BCL version");
                cb.WriteLine("[EditorBrowsable(EditorBrowsableState.Never)]");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Append(T item) => Add(item);");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Adds an object to the end of the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"item\">The object to be added to the end of the");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. The value can be <c>null</c> for");
                cb.WriteLine("/// reference types.</param>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/> accepts <c>null</c> as a valid value for reference types");
                cb.WriteLine("/// and allows duplicate elements.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If the new <see cref=\"Count\"/> (the current <see cref=\"Count\"/> plus the length of the source span) will be");
                cb.WriteLine("/// greater than <see cref=\"Capacity\"/>, the capacity of the <see cref=\"ValueListBuilder{T}\"/> is increased by");
                cb.WriteLine("/// automatically reallocating the internal array from the shared array pool to accommodate the new elements,");
                cb.WriteLine("/// and the existing elements are copied to the new array before the new elements are added.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Add(T item)");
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


                cb.WriteLine("// For compatibility with the BCL version");
                cb.WriteLine("[EditorBrowsable(EditorBrowsableState.Never)]");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Append(scoped ReadOnlySpan<T> source) => AddRange(source);");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Adds the elements of the specified span to the end of the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"source\">The read-only span whose elements should be added to the end of the");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. The span may contain elements that are <c>null</c>");
                cb.WriteLine("/// if type <typeparamref name=\"T\"/> is a reference type.</param>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/> accepts <c>null</c> as a valid value for reference types");
                cb.WriteLine("/// and allows duplicate elements.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If the new <see cref=\"Count\"/> (the current <see cref=\"Count\"/> plus the length of the source span) will be");
                cb.WriteLine("/// greater than <see cref=\"Capacity\"/>, the capacity of the <see cref=\"ValueListBuilder{T}\"/> is increased by");
                cb.WriteLine("/// automatically reallocating the internal array from the shared array pool to accommodate the new elements,");
                cb.WriteLine("/// and the existing elements are copied to the new array before the new elements are added.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// The order of the elements in the source is preserved in the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void AddRange(scoped ReadOnlySpan<T> source)");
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

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Adds the elements of the specified collection to the end of the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"source\">The collection whose elements should be added to the end of the");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. The collection itself cannot be <c>null</c>, but it");
                cb.WriteLine("/// can contain elements that are <c>null</c> if type <typeparamref name=\"T\"/>");
                cb.WriteLine("/// is a reference type.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentNullException\"><paramref name=\"collection\"/> is <c>null</c>.</exception>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/> accepts <c>null</c> as a valid value for reference types");
                cb.WriteLine("/// and allows duplicate elements.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If the new <see cref=\"Count\"/> (the current <see cref=\"Count\"/> plus the length of the source span) will be");
                cb.WriteLine("/// greater than <see cref=\"Capacity\"/>, the capacity of the <see cref=\"ValueListBuilder{T}\"/> is increased by");
                cb.WriteLine("/// automatically reallocating the internal array from the shared array pool to accommodate the new elements,");
                cb.WriteLine("/// and the existing elements are copied to the new array before the new elements are added.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// The order of the elements in the collection is preserved in the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("public void AddRange(IEnumerable<T> collection)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (collection is null)");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("throw new ArgumentNullException(nameof(collection));");
                    });
                    
                    if (includesJ2N_2_2_Or_Greater)
                    {
                        cb.WriteLine();
                        cb.WriteLine("if (collection is JCG.List<T> j2nList)");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("AddRange(J2N.Runtime.InteropServices.CollectionMarshal.AsSpan(j2nList));");
                            cb.WriteLine("return;");
                        });
                        cb.WriteLine("}");
                    }

                    cb.WriteLine();
                    cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
                    cb.WriteLine("if (collection is List<T> bclList)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("AddRange(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(bclList));");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLineUnindented("#endif");

                    cb.WriteLine();
                    cb.WriteLine("if (collection is ICollection<T> c)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("int count = c.Count;");
                        cb.WriteLine("if (count > 0)");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("if (_span.Length - _pos < count)");
                            cb.WriteLine("{");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("Grow(checked(_pos + count));");
                            });
                            cb.WriteLine("}");
                            cb.WriteLine();
                            cb.WriteLine("if (_arrayFromPool is not null)");
                            cb.WriteLine("{");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("c.CopyTo(_arrayFromPool, _pos);");
                                cb.WriteLine("_pos += count;");
                            });
                            cb.WriteLine("}");
                            cb.WriteLine("else");
                            cb.WriteLine("{");
                            cb.IndentBlock(() =>
                            {
                                cb.WriteLine("foreach (T item in c)");
                                cb.IndentBlock(() =>
                                {
                                    cb.WriteLine("Add(item);");
                                });
                            });
                            cb.WriteLine("}");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("else");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("foreach (T item in collection)");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("Add(item);");
                        });
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Inserts an element into the <see cref=\"ValueListBuilder{T}\"/> at the specified index.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"index\">The zero-based index at which <paramref name=\"item\"/> should be inserted.</param>");
                cb.WriteLine("/// <param name=\"item\">The object to insert. The value can be <c>null</c> for reference types.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> is less than 0.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// -or-");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"index\"/> is greater than <see cref=\"Count\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/> accepts <c>null</c> as a valid value for reference types");
                cb.WriteLine("/// and allows duplicate elements.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If the new <see cref=\"Count\"/> (the current <see cref=\"Count\"/> plus the length of the source span) will be");
                cb.WriteLine("/// greater than <see cref=\"Capacity\"/>, the capacity of the <see cref=\"ValueListBuilder{T}\"/> is increased by");
                cb.WriteLine("/// automatically reallocating the internal array from the shared array pool to accommodate the new elements,");
                cb.WriteLine("/// and the existing elements are copied to the new array before the new elements are added.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If <paramref name=\"index\"/> is equal to <see cref=\"Count\"/>, the elements are added to the");
                cb.WriteLine("/// end of the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Insert(int index, T item)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if ((uint)index > (uint)_pos)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(index));");
                    cb.WriteLine();
                    cb.WriteLine("MakeRoom(index, 1);");
                    cb.WriteLine("_span[index] = item;");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("// For compatibility with the BCL version");
                cb.WriteLine("[EditorBrowsable(EditorBrowsableState.Never)]");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void Insert(int index, scoped ReadOnlySpan<T> source) => InsertRange(index, source);");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Inserts the elements of a span into the <see cref=\"ValueListBuilder{T}\"/> at the specified index.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"index\">The zero-based index at which the new elements should be inserted.</param>");
                cb.WriteLine("/// <param name=\"source\">The read-only span whose elements should be inserted into the");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/>. The span can contain elements that are <c>null</c> if");
                cb.WriteLine("/// type <typeparamref name=\"T\"/> is a reference type.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> is less than 0.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// -or-");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"index\"/> is greater than <see cref=\"Count\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// <see cref=\"ValueListBuilder{T}\"/> accepts <c>null</c> as a valid value for reference types");
                cb.WriteLine("/// and allows duplicate elements.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If the new <see cref=\"Count\"/> (the current <see cref=\"Count\"/> plus the length of the source span) will be");
                cb.WriteLine("/// greater than <see cref=\"Capacity\"/>, the capacity of the <see cref=\"ValueListBuilder{T}\"/> is increased by");
                cb.WriteLine("/// automatically reallocating the internal array from the shared array pool to accommodate the new elements,");
                cb.WriteLine("/// and the existing elements are copied to the new array before the new elements are added.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If <paramref name=\"index\"/> is equal to <see cref=\"Count\"/>, the elements are added to the");
                cb.WriteLine("/// end of the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// The order of the elements in the source is preserved in the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </remarks>");
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("public void InsertRange(int index, scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if ((uint)index > (uint)_pos)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(index));");
                    cb.WriteLine();
                    cb.WriteLine("if (source.IsEmpty)");
                    cb.WriteLine("return;");
                    cb.WriteLine();
                    cb.WriteLine("if (_span.Overlaps(source, out int sourceOffset))");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("InsertOverlapping(index, sourceOffset, source.Length);");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("InsertCore(index, source);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("private void InsertCore(int index, scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (source.IsEmpty)");
                    cb.WriteLine("return;");
                    cb.WriteLine();
                    cb.WriteLine("MakeRoom(index, source.Length);");
                    cb.WriteLine("ReplaceInPlace(index, source);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private void InsertOverlapping(int index, int sourceOffset, int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert((uint)index <= (uint)_pos);");
                    cb.WriteLine("Debug.Assert(count > 0);");
                    cb.WriteLine("Debug.Assert((uint)sourceOffset <= (uint)_span.Length);");
                    cb.WriteLine("Debug.Assert((uint)count <= (uint)(_span.Length - sourceOffset));");
                    cb.WriteLine();
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine();
                    cb.WriteLine("bool entirelyWithinLiveBuffer =");
                    cb.WriteLine("(uint)sourceOffset <= (uint)pos &&");
                    cb.WriteLine("(uint)count <= (uint)(pos - sourceOffset);");
                    cb.WriteLine();
                    cb.WriteLine("if (entirelyWithinLiveBuffer)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("InsertFromSelfCore(index, sourceOffset, count);");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("InsertWithSnapshot(index, sourceOffset, count);");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("[MethodImpl(MethodImplOptions.NoInlining)]");
                cb.WriteLine("private void InsertWithSnapshot(int index, int sourceOffset, int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("T[]? buffer = ArrayPool<T>.Shared.Rent(count);");
                    cb.WriteLine("try");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Span<T> temp = buffer.AsSpan(0, count);");
                        cb.WriteLine("_span.Slice(sourceOffset, count).CopyTo(temp);");
                        cb.WriteLine();
                        cb.WriteLine("InsertCore(index, temp);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("finally");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("if (RuntimeHelper.IsReferenceOrContainsReferences<T>())");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            //cb.WriteLine("ArrayPool<T>.Shared.Return(buffer, count);");
                            cb.WriteLine("// clear only up to the current position, since that's all that was used");
                            cb.WriteLine("buffer.AsSpan(0, count).Clear();");
                            cb.WriteLine("ArrayPool<T>.Shared.Return(buffer);");
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("else");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("ArrayPool<T>.Shared.Return(buffer);");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("internal void InsertFromSelfCore(int index, int startIndex, int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine();
                    cb.WriteLine("Debug.Assert(count >= 0);");
                    cb.WriteLine("Debug.Assert((uint)index <= (uint)pos);");
                    cb.WriteLine("Debug.Assert((uint)startIndex <= (uint)pos);");
                    cb.WriteLine("Debug.Assert(count <= pos - startIndex);");
                    cb.WriteLine();
                    cb.WriteLine("if (count == 0)");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine();
                    cb.WriteLine("// Inserting inside the source range splits the original source");
                    cb.WriteLine("// when MakeRoom shifts the tail. Preserve it before making room.");
                    cb.WriteLine("if (index > startIndex && index < startIndex + count)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("InsertWithSnapshot(index, startIndex, count);");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("// MakeRoom is safe here because the source is identified by an");
                    cb.WriteLine("// offset into the live portion of the builder.");
                    cb.WriteLine("MakeRoom(index, count);");
                    cb.WriteLine();
                    cb.WriteLine("if (index <= startIndex)");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("startIndex += count;");
                    });
                    cb.WriteLine();
                    cb.WriteLine("_span.Slice(startIndex, count).CopyTo(_span.Slice(index, count));");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Appends and returns a writable <see cref=\"Span{T}\"/> of the specified length to this builder.");
                cb.WriteLine("/// Writes to the returned span update the value of this instance.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"length\">The number of elements to append to this instance.</param>");
                cb.WriteLine("/// <returns>A <see cref=\"Span{T}\"/> wrapping a block of memory that is appended to the existing");
                cb.WriteLine("/// sequence of elements. The span may be written to by the caller to update this instance.</returns>");
                cb.WriteLine("/// <remarks><paramref name=\"length\"/> range checking is performed by <see cref=\"Debug.Assert(bool)\"/>.</remarks>");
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
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Attempts to copy the current <see cref=\"ValueListBuilder{T}\"/> to a destination");
                cb.WriteLine("/// <see cref=\"Span{T}\"/> and returns a value that indicates whether the copy operation");
                cb.WriteLine("/// succeeded.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"destination\">The target of the copy operation.</param>");
                cb.WriteLine("/// <param name=\"itemsWritten\">Upon successful return, contains the number of elements that");
                cb.WriteLine("/// were copied to <paramref name=\"destination\"/>.</param>");
                cb.WriteLine("/// <returns><c>true</c> if the copy operation succeeded; otherwise, <c>false</c>.</returns>");
                cb.WriteLine("/// <remarks>");
                cb.WriteLine("/// This method copies all of the elements in current <see cref=\"ValueListBuilder{T}\"/>");
                cb.WriteLine("/// to <paramref name=\"destination\"/> even if the backing memory and <paramref name=\"destination\"/>");
                cb.WriteLine("/// overlap.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// If <paramref name=\"destination\"/> is shorter than the <see cref=\"ValueListBuilder{T}\"/>,");
                cb.WriteLine("/// this method returns <c>false</c>, and no data is written to destination.");
                cb.WriteLine("/// </remarks>");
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
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Reverses the order of the elements in the entire <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <returns><c>true</c> if the list was reversed; otherwise <c>false</c>.</returns>");
                cb.WriteLine("public void Reverse()");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("_span.Slice(0, _pos).Reverse();");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Reverses the order of the elements in the specified range.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"index\">The zero-based starting index of the range to reverse.</param>");
                cb.WriteLine("/// <param name=\"count\">The number of elements in the range to reverse.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> is less than 0.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// -or-");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"count\"/> is less than 0.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <exception cref=\"ArgumentException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> and <paramref name=\"count\"/> do not denote a valid range");
                cb.WriteLine("/// of elements in the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("public void Reverse(int index, int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (index < 0)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(index));");
                    cb.WriteLine("if (count < 0)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(count));");
                    cb.WriteLine("if (_pos - index < count)");
                    cb.WriteLine("throw new ArgumentException(\"Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the collection.\");");
                    cb.WriteLine();
                    cb.WriteLine("_span.Slice(index, count).Reverse();");
                });
                cb.WriteLine("}");
                cb.WriteLine();

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Sorts the elements in the entire <see cref=\"ValueListBuilder{T}\"/> using the default comparer.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <exception cref=\"InvalidOperationException\">");
                cb.WriteLine("/// The default comparer <see cref=\"System.Collections.Generic.Comparer{T}.Default\"/> cannot");
                cb.WriteLine("/// find an implementation of the <see cref=\"IComparable{T}\"/> generic interface or the");
                cb.WriteLine("/// <see cref=\"IComparable\"/> interface for type <typeparamref name=\"T\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("public void Sort()");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
                    cb.WriteLine("_span.Slice(0, _pos).Sort();");
                    cb.WriteLineUnindented("#else");
                    cb.WriteLine("SortFallback(0, _pos, comparer: null);");
                    cb.WriteLineUnindented("#endif");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Sorts the elements in the entire <see cref=\"ValueListBuilder{T}\"/> using the specified comparer.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <typeparam name=\"TComparer\">The type of the comparer to use to compare elements.</typeparam>");
                cb.WriteLine("/// <param name=\"comparer\">The <see cref=\"IComparer{T}\"/> implementation to use when comparing");
                cb.WriteLine("/// elements, or <c>null</c> to use the default comparer <see cref=\"System.Collections.Generic.Comparer{T}.Default\"/>.</param>");
                cb.WriteLine("/// <exception cref=\"InvalidOperationException\">");
                cb.WriteLine("/// <paramref name=\"comparer\"/> is <c>null</c>, and the default comparer");
                cb.WriteLine("/// <see cref=\"System.Collections.Generic.Comparer{T}.Default\"/> cannot find an implementation");
                cb.WriteLine("/// of the <see cref=\"IComparable{T}\"/> generic interface or the <see cref=\"IComparable\"/>");
                cb.WriteLine("/// interface for type <typeparamref name=\"T\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <exception cref=\"ArgumentException\">");
                cb.WriteLine("/// The implementation of <paramref name=\"comparer\"/> caused an error during the sort.");
                cb.WriteLine("/// For example, <paramref name=\"comparer\"/> might not return 0 when comparing an item with itself.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("public void Sort<TComparer>(TComparer? comparer) where TComparer : IComparer<T>");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
                    cb.WriteLine("_span.Slice(0, _pos).Sort(comparer);");
                    cb.WriteLineUnindented("#else");
                    cb.WriteLine("SortFallback(0, _pos, comparer);");
                    cb.WriteLineUnindented("#endif");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Sorts the elements in a range of elements in <see cref=\"ValueListBuilder{T}\"/> using");
                cb.WriteLine("/// the specified comparer.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <typeparam name=\"TComparer\">The type of the comparer to use to compare elements.</typeparam>");
                cb.WriteLine("/// <param name=\"index\">The zero-based starting index of the range to sort.</param>");
                cb.WriteLine("/// <param name=\"count\">The length of the range to sort.</param>");
                cb.WriteLine("/// <param name=\"comparer\">The <see cref=\"IComparer{T}\"/> implementation to use when comparing");
                cb.WriteLine("/// elements, or <c>null</c> to use the default comparer <see cref=\"System.Collections.Generic.Comparer{T}.Default\"/>.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentOutOfRangeException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> is less than 0.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// -or-");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// <paramref name=\"count\"/> is less than 0.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <exception cref=\"ArgumentException\">");
                cb.WriteLine("/// <paramref name=\"index\"/> and <paramref name=\"count\"/> do not denote a valid range");
                cb.WriteLine("/// of elements in the <see cref=\"ValueListBuilder{T}\"/>.");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// -or-");
                cb.WriteLine("/// <para/>");
                cb.WriteLine("/// The implementation of <paramref name=\"comparer\"/> caused an error during the sort. For example,");
                cb.WriteLine("/// <paramref name=\"comparer\"/> might not return 0 when comparing an item with itself.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("/// <exception cref=\"InvalidOperationException\">");
                cb.WriteLine("/// <paramref name=\"comparer\"/> is <c>null</c>, and the default comparer");
                cb.WriteLine("/// <see cref=\"System.Collections.Generic.Comparer{T}.Default\"/> cannot find an implementation");
                cb.WriteLine("/// of the <see cref=\"IComparable{T}\"/> generic interface or the <see cref=\"IComparable\"/>");
                cb.WriteLine("/// interface for type <typeparamref name=\"T\"/>.");
                cb.WriteLine("/// </exception>");
                cb.WriteLine("public void Sort<TComparer>(int index, int count, TComparer? comparer) where TComparer : IComparer<T>");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (index < 0)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(index));");
                    cb.WriteLine("if (count < 0)");
                    cb.WriteLine("throw new ArgumentOutOfRangeException(nameof(count));");
                    cb.WriteLine("if (_pos - index < count)");
                    cb.WriteLine("throw new ArgumentException(\"Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the collection.\");");
                    cb.WriteLine();
                    cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
                    cb.WriteLine("_span.Slice(index, count).Sort(comparer);");
                    cb.WriteLineUnindented("#else");
                    cb.WriteLine("SortFallback(index, count, comparer);");
                    cb.WriteLineUnindented("#endif");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Sorts the elements in the entire <see cref=\"ValueListBuilder{T}\"/> using the");
                cb.WriteLine("/// specified <see cref=\"Comparison{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"comparison\">The <see cref=\"Comparison{T}\"/> to use when comparing elements.</param>");
                cb.WriteLine("/// <exception cref=\"ArgumentNullException\"><paramref name=\"comparison\"/> is <c>null</c>.</exception>");
                cb.WriteLine("/// <exception cref=\"ArgumentException\">The implementation of <paramref name=\"comparison\"/> caused");
                cb.WriteLine("/// an error during the sort. For example, comparison might not return 0 when comparing an item");
                cb.WriteLine("/// with itself.</exception>");
                cb.WriteLine("public void Sort(Comparison<T> comparison)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (comparison is null)");
                    cb.WriteLine("throw new ArgumentNullException(nameof(comparison));");
                    cb.WriteLine();
                    cb.WriteLineUnindented("#if NET5_0_OR_GREATER");
                    cb.WriteLine("_span.Slice(0, _pos).Sort(comparison);");
                    cb.WriteLineUnindented("#else");
                    cb.WriteLine("SortFallback(0, _pos, new ComparisonComparer(comparison));");
                    cb.WriteLineUnindented("#endif");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLineUnindented("#if !NET5_0_OR_GREATER");
                cb.WriteLine("private void SortFallback(int index, int count, IComparer<T>? comparer)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (_arrayFromPool is not null)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("Array.Sort(_arrayFromPool, index, count, comparer);");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("T[] buffer = ArrayPool<T>.Shared.Rent(count);");
                    cb.WriteLine("try");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("_span.Slice(index, count).CopyTo(buffer);");
                        cb.WriteLine("Array.Sort(buffer, 0, count, comparer);");
                        cb.WriteLine("buffer.AsSpan(0, count).CopyTo(_span.Slice(index, count));");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine("finally");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("if (RuntimeHelper.IsReferenceOrContainsReferences<T>())");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            //cb.WriteLine("ArrayPool<T>.Shared.Return(buffer, count);");
                            cb.WriteLine("// clear only up to the current count, since that's all that was used");
                            cb.WriteLine("buffer.AsSpan(0, count).Clear();");
                            cb.WriteLine("ArrayPool<T>.Shared.Return(buffer);");
                        });
                        cb.WriteLine("}");
                        cb.WriteLine("else");
                        cb.WriteLine("{");
                        cb.IndentBlock(() =>
                        {
                            cb.WriteLine("ArrayPool<T>.Shared.Return(buffer);");
                        });
                        cb.WriteLine("}");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("private sealed class ComparisonComparer : IComparer<T>");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("private readonly Comparison<T> _comparison;");
                    cb.WriteLine();
                    cb.WriteLine("public ComparisonComparer(Comparison<T> comparison)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("_comparison = comparison;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("public int Compare(T? x, T? y)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("return _comparison(x!, y!);");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLineUnindented("#endif");
                cb.WriteLine();

                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Returns any rented memory to the shared <see cref=\"ArrayPool{T}\"/>.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <remarks>As a best practice, this method should be called with a using block or in a finally block to ensure");
                cb.WriteLine("/// there are no array pool leaks, especially if it is unknown whether the initial buffer is large enough or there");
                cb.WriteLine("/// is a chance of an exception during the building operation.</remarks>");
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
                    cb.WriteLine("Debug.Assert(_pos > _span.Length - additionalCapacityBeyondPos,");
                    cb.WriteLine("\"Grow called incorrectly, no resize is needed.\");");
                    cb.WriteLine();
                    cb.WriteLine("int newCapacity = CalculateNewArrayLength(additionalCapacityBeyondPos);");
                    cb.WriteLine();
                    cb.WriteLine("T[] array = ArrayPool<T>.Shared.Rent(newCapacity);");
                    cb.WriteLine("_span.CopyTo(array);");
                    cb.WriteLine();
                    cb.WriteLine("T[]? toReturn = _arrayFromPool;");
                    cb.WriteLine("_span = _arrayFromPool = array;");
                    cb.WriteLine();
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
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Creates a gap at a logical index with the specified count,");
                cb.WriteLine("/// allocating a new buffer if necessary.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"index\">The logical index in this builder.</param>");
                cb.WriteLine("/// <param name=\"count\">The number of elements in the gap.</param>");
                cb.WriteLine("private void MakeRoom(int index, int count)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(count > 0);");
                    cb.WriteLine("Debug.Assert((uint)index <= (uint)_pos);");
                    cb.WriteLine();
                    cb.WriteLine("int pos = _pos;");
                    cb.WriteLine("Span<T> span = _span;");
                    cb.WriteLine();
                    cb.WriteLine("// Ensure the requested capacity is representable.");
                    cb.WriteLine("if (count > int.MaxValue - pos)");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("throw new OutOfMemoryException();");
                    });
                    cb.WriteLine();
                    cb.WriteLine("int requiredCapacity = pos + count;");
                    cb.WriteLine();
                    cb.WriteLine("// There is enough room in the current buffer. Shift the tail");
                    cb.WriteLine("// to the right, leaving a gap at the requested index.");
                    cb.WriteLine("if (requiredCapacity <= span.Length)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("span.Slice(index, pos - index).CopyTo(span.Slice(index + count));");
                        cb.WriteLine();
                        cb.WriteLine("_pos = requiredCapacity;");
                        cb.WriteLine("return;");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("// Allocate a replacement buffer with enough capacity.");
                    cb.WriteLine("int newCapacity = CalculateNewArrayLength(count);");
                    cb.WriteLine("T[] newArray = ArrayPool<T>.Shared.Rent(newCapacity);");
                    cb.WriteLine();
                    cb.WriteLine("// Copy the head to its original position.");
                    cb.WriteLine("if (index > 0)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("span.Slice(0, index).CopyTo(newArray);");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("// Copy the tail after the gap.");
                    cb.WriteLine("int tailCount = pos - index;");
                    cb.WriteLine("if (tailCount > 0)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("span.Slice(index, tailCount).CopyTo(newArray.AsSpan(index + count));");
                    });
                    cb.WriteLine("}");
                    cb.WriteLine();
                    cb.WriteLine("// Replace the backing storage.");
                    cb.WriteLine("T[]? toReturn = _arrayFromPool;");
                    cb.WriteLine("_span = _arrayFromPool = newArray;");
                    cb.WriteLine("_pos = requiredCapacity;");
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
                cb.WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");
                cb.WriteLine("private void ReplaceInPlace(int index, scoped ReadOnlySpan<T> source)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("if (!source.IsEmpty)");
                    cb.WriteLine("{");
                    cb.IndentBlock(() =>
                    {
                        cb.WriteLine("source.CopyTo(_span.Slice(index, source.Length));");
                    });
                    cb.WriteLine("}");
                });
                cb.WriteLine("}");
                cb.WriteLine();
                cb.WriteLine("/// <summary>");
                cb.WriteLine("/// Calculates the preferred capacity for the internal buffer, either by");
                cb.WriteLine("/// doubling its current size or by adding the requested capacity to the");
                cb.WriteLine("/// current position, whichever is greater.");
                cb.WriteLine("/// </summary>");
                cb.WriteLine("/// <param name=\"additionalCapacityBeyondPos\">");
                cb.WriteLine("/// Number of elements requested beyond the current position.");
                cb.WriteLine("/// </param>");
                cb.WriteLine("private int CalculateNewArrayLength(int additionalCapacityBeyondPos)");
                cb.WriteLine("{");
                cb.IndentBlock(() =>
                {
                    cb.WriteLine("Debug.Assert(additionalCapacityBeyondPos > 0);");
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
                    cb.WriteLine("return nextCapacity;");
                });
                cb.WriteLine("}");
            });
            cb.WriteLine("}");
        }
    }
}
