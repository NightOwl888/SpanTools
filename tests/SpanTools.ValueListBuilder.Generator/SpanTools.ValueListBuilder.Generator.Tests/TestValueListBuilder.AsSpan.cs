// Source: https://github.com/dotnet/runtime/blob/v9.0.1/src/libraries/System.Memory/tests/ReadOnlySpan/AsSpan.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using SpanTools.TestUtilities.Xunit;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xunit;

#if FEATURE_NAMESPACE_MYNAMESPACE
using MyNamespace;
#elif FEATURE_NAMESPACE_LUCENENET
using Lucene.Net;
#elif FEATURE_NAMESPACE_GLOBAL
// Global namespace
#endif

namespace SpanTools.Generator.Tests
{
    public partial class TestValueListBuilder
    {
        [Fact]
        public static void AsSpanNullary()
        {
            Span<char> buffer = stackalloc char[10];
            "Hello".AsSpan().CopyTo(buffer);
            using var s = new ValueListBuilder<char>(buffer);
            ReadOnlySpan<char> span = s.AsSpan();
            char[] expected = s.AsSpan().ToArray();
            span.Validate(expected);
        }

        [Fact]
        public static void AsSpanEmptyString()
        {
            Span<char> buffer = stackalloc char[1];
            using var s = new ValueListBuilder<char>(buffer);
            ReadOnlySpan<char> span = s.AsSpan();
            span.ValidateNonNullEmpty();
        }


        [Theory]
        [MemberData(nameof(TestHelpers.StringSliceTestData), MemberType = typeof(TestHelpers))]
        public static void AsSpan_StartAndLength(string textStr, int start, int length)
        {
            Span<char> scratchBuffer = stackalloc char[textStr.Length];
            ValueListBuilder<char> text = new ValueListBuilder<char>(scratchBuffer);

            try
            {
                text.Append(textStr.AsSpan());

                if (start == -1)
                {
                    Validate(ref text, 0, text.Length, text.AsSpan());
                    Validate(ref text, 0, text.Length, text.AsSpan(0));
                }
                else if (length == -1)
                {
                    Validate(ref text, start, text.Length - start, text.AsSpan(start));
                }
                else
                {
                    Validate(ref text, start, length, text.AsSpan(start, length));
                }
            }
            finally
            {
                text.Dispose();
            }

            static void Validate(ref ValueListBuilder<char> text, int start, int length, ReadOnlySpan<char> span)
            {
                Assert.Equal(length, span.Length);
                ReadOnlySpan<char> fullSpan = text.AsSpan();
                Assert.True(span.SequenceEqual(fullSpan.Slice(start, length)));
                IntPtr actualOffset = Unsafe.ByteOffset(ref MemoryMarshal.GetReference(fullSpan), ref MemoryMarshal.GetReference(span));
                Assert.Equal((IntPtr)(start * sizeof(char)), actualOffset);
            }
        }
    }
}
