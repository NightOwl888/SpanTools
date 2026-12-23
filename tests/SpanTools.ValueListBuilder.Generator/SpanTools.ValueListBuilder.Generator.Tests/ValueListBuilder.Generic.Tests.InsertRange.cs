// Based on: https://github.com/dotnet/dotnet/blob/v11.0.100/src/runtime/src/libraries/System.Collections/tests/Generic/List/List.Generic.Tests.InsertRange.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using SpanTools.TestUtilities.Xunit;
using System;
using Xunit;
using System.Collections.Generic;


#if FEATURE_NAMESPACE_MYNAMESPACE
using MyNamespace;
#elif FEATURE_NAMESPACE_LUCENENET
using Lucene.Net;
#elif FEATURE_NAMESPACE_GLOBAL
// Global namespace
#endif

namespace SpanTools.Generator.Tests
{
    public partial class ValueListBuilder_Generic_Tests<T>
    {
        [Fact]
        public void InsertRange_InvalidArgs_Throws()
        {
            //AssertExtensions.Throws<ArgumentNullException>("list", () => ListExtensions.InsertRange(null!, 0, ReadOnlySpan<int>.Empty));
            //AssertExtensions.Throws<ArgumentNullException>("list", () => ListExtensions.InsertRange(null!, 0, new ReadOnlySpan<int>(new int[1])));

            AssertExtensions.Throws<ArgumentOutOfRangeException>("index", () => new ValueListBuilder<T>().InsertRange(1, ReadOnlySpan<T>.Empty));
            AssertExtensions.Throws<ArgumentOutOfRangeException>("index", () => new ValueListBuilder<T>().InsertRange(-1, ReadOnlySpan<T>.Empty));
        }

        [Fact]
        public void InsertRange_MatchesExpectedContents()
        {
            //var list = new List<int>();
            using var list = new ValueListBuilder<int>(stackalloc int[16]);

            list.InsertRange(0, ReadOnlySpan<int>.Empty);
            Assert.Equal(0, list.Count);

            list.InsertRange(0, (ReadOnlySpan<int>)new int[] { 3, 2, 1 });
            Assert.Equal(3, list.Count);
            Assert.Equal(new[] { 3, 2, 1 }, list.AsSpan());

            list.InsertRange(0, (ReadOnlySpan<int>)new int[] { 6, 5, 4 });
            Assert.Equal(6, list.Count);
            Assert.Equal(new[] { 6, 5, 4, 3, 2, 1 }, list.AsSpan());

            list.InsertRange(6, (ReadOnlySpan<int>)new int[] { 0, -1, -2 });
            Assert.Equal(9, list.Count);
            Assert.Equal(new[] { 6, 5, 4, 3, 2, 1, 0, -1, -2 }, list.AsSpan());

            list.InsertRange(3, (ReadOnlySpan<int>)new int[] { 100, 99, 98 }.AsSpan());
            Assert.Equal(12, list.Count);
            Assert.Equal(new[] { 6, 5, 4, 100, 99, 98, 3, 2, 1, 0, -1, -2 }, list.AsSpan());
        }

        [Theory]
        [InlineData(10, 0, 4)]  // Source entirely before insertion point.
        [InlineData(5, 2, 3)]   // Source immediately before insertion point.
        [InlineData(5, 10, 4)]  // Source entirely after insertion point.
        [InlineData(5, 5, 3)]   // Source starts at insertion point.
        [InlineData(0, 10, 4)]  // Insert at beginning from middle.
        [InlineData(16, 0, 4)]  // Insert at end from beginning.
        [InlineData(10, 8, 6)]  // Source spans insertion point.
        [InlineData(8, 5, 10)]  // Insertion point inside source.
        [InlineData(16, 0, 16)] // Entire buffer.
        [InlineData(10, 5, 0)]  // Empty source.
        public void InsertRange_Overlapping(int index, int sourceIndex, int sourceLength)
        {
            var list = new ValueListBuilder<T>(16);
            try
            {
                WriteData(ref list, 16);

                // Create an independent expected result before modifying the builder.
                T[] original = list.AsSpan().ToArray();
                T[] source = original.AsSpan(sourceIndex, sourceLength).ToArray();

                var expected = new List<T>(original);
                expected.InsertRange(index, source);

                // The source span refers to the builder's own storage.
                list.InsertRange(index, list.AsSpan().Slice(sourceIndex, sourceLength));

                Assert.Equal(expected.ToArray(), list.AsSpan().ToArray());
            }
            finally
            {
                list.Dispose();
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(15)]
        [InlineData(16)]
        public void InsertRange_ReallocationMove_MatchesExpectedContents(int index)
        {
            var list = new ValueListBuilder<T>(16);
            try
            {
                WriteData(ref list, 16);

                T[] original = list.AsSpan().ToArray();

                T[] inserted = new T[]
                {
                    CreateT(1000),
                    CreateT(1001),
                    CreateT(1002)
                };

                var expected = new List<T>(original);
                expected.InsertRange(index, inserted);

                list.InsertRange(index, inserted);

                Assert.Equal(expected.ToArray(), list.AsSpan().ToArray());
            }
            finally
            {
                list.Dispose();
            }
        }
    }
}
