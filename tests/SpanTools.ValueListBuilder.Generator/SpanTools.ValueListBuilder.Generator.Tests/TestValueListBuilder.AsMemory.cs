// Source: https://github.com/dotnet/runtime/blob/v9.0.1/src/libraries/System.Memory/tests/Memory/AsMemory.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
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
#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS

    public partial class TestValueListBuilder
    {
        [Theory]
        [InlineData(0, 0)]
        [InlineData(3, 0)]
        [InlineData(3, 1)]
        [InlineData(3, 2)]
        [InlineData(3, 3)]
        [InlineData(10, 0)]
        [InlineData(10, 3)]
        [InlineData(10, 10)]
        public static void AsMemoryWithStart(int length, int start)
        {
            using var a = new ValueListBuilder<char>(length);
            for (int i = 0; i < length; i++)
            {
                a.Append('\0');
            }
            ReadOnlyMemory<char> m = a.AsMemory(start);
            Assert.Equal(length - start, m.Length);
            if (start != length)
            {
                a[start] = (char)42;
                Assert.Equal(42, m.Span[0]);
            }
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(3, 0, 3)]
        [InlineData(3, 1, 2)]
        [InlineData(3, 2, 1)]
        [InlineData(3, 3, 0)]
        [InlineData(10, 0, 5)]
        [InlineData(10, 3, 2)]
        public static void AsMemoryWithStartAndLength(int length, int start, int subLength)
        {
            using var a = new ValueListBuilder<char>(length);
            for (int i = 0; i < length; i++)
            {
                a.Append('\0');
            }
            ReadOnlyMemory<char> m = a.AsMemory(start, subLength);
            Assert.Equal(subLength, m.Length);
            if (subLength != 0)
            {
                a[start] = (char)42;
                Assert.Equal(42, m.Span[0]);
            }
        }
    }

#endif
}
