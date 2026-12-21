// Based on: https://github.com/dotnet/runtime/blob/v10.0.16/src/libraries/System.Memory/tests/ArrayBufferWriter/ArrayBufferWriterTests.T.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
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
    public abstract class TestValueListBuilder_BufferWriter<T> where T : IEquatable<T>
    {
        [Fact]
        public void Advance()
        {
            {
                using var output = new ValueListBuilder<T>(16);
                int capacity = output.Capacity;
                Assert.Equal(capacity, output.FreeCapacity);
                output.Advance(output.FreeCapacity);
                Assert.Equal(capacity, output.Length);
                Assert.Equal(0, output.FreeCapacity);
            }

            {
                using var output = new ValueListBuilder<T>();
                output.Advance(output.Capacity);
                Assert.Equal(output.Capacity, output.Length);
                Assert.Equal(0, output.FreeCapacity);
                int previousCapacity = output.Capacity;
                Span<T> _ = output.GetSpan();
                Assert.True(output.Capacity > previousCapacity);
            }

#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS
            {
                var output = new ValueListBuilder<T>(256);
                try
                {
                    WriteData(ref output, 2);
                    ReadOnlyMemory<T> previousMemory = output.AsMemory();
                    ReadOnlySpan<T> previousSpan = output.AsSpan();
                    Assert.True(previousSpan.SequenceEqual(previousMemory.Span));
                    output.Advance(10);
                    Assert.False(previousMemory.Span.SequenceEqual(output.AsMemory().Span));
                    Assert.False(previousSpan.SequenceEqual(output.AsSpan()));
                    Assert.True(output.AsSpan().SequenceEqual(output.AsMemory().Span));
                }
                finally
                {
                    output.Dispose();
                }
            }

            {
                var output = new ValueListBuilder<T>();
                try
                {
                    _ = output.GetSpan(20);
                    WriteData(ref output, 10);
                    ReadOnlyMemory<T> previousMemory = output.AsMemory();
                    ReadOnlySpan<T> previousSpan = output.AsSpan();
                    Assert.True(previousSpan.SequenceEqual(previousMemory.Span));
                    //Assert.Throws<InvalidOperationException>(() => output.Advance(247));
                    output.Advance(10);
                    Assert.False(previousMemory.Span.SequenceEqual(output.AsMemory().Span));
                    Assert.False(previousSpan.SequenceEqual(output.AsSpan()));
                    Assert.True(output.AsSpan().SequenceEqual(output.AsMemory().Span));
                }
                finally
                {
                    output.Dispose();
                }
            }
#endif
        }

#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS
        [Fact]
        public void AdvanceZero()
        {
            var output = new ValueListBuilder<T>();
            try
            {
                WriteData(ref output, 2);
                Assert.Equal(2, output.Length);
                ReadOnlyMemory<T> previousMemory = output.AsMemory();
                ReadOnlySpan<T> previousSpan = output.AsSpan();
                Assert.True(previousSpan.SequenceEqual(previousMemory.Span));
                output.Advance(0);
                Assert.Equal(2, output.Length);
                Assert.True(previousMemory.Span.SequenceEqual(output.AsMemory().Span));
                Assert.True(previousSpan.SequenceEqual(output.AsSpan()));
                Assert.True(output.AsSpan().SequenceEqual(output.AsMemory().Span));
            }
            finally
            {
                output.Dispose();
            }
        }
#endif

        //[Fact]
        //public void InvalidAdvance()
        //{
        //    {
        //        using var output = new ValueListBuilder<T>();
        //        Assert.Throws<ArgumentException>(() => output.Advance(-1));
        //        Assert.Throws<InvalidOperationException>(() => output.Advance(output.Capacity + 1));
        //    }

        //    {
        //        using var output = new ValueListBuilder<T>();
        //        WriteData(output, 100);
        //        Assert.Throws<InvalidOperationException>(() => output.Advance(output.FreeCapacity + 1));
        //    }
        //}

        [Fact]
        public void GetSpan_DefaultCtor()
        {
            using var output = new ValueListBuilder<T>();
            Assert.Equal(0, output.Length);
            Assert.Equal(0, output.Capacity);
            Span<T> span = output.GetSpan();
            Assert.True(span.Length > 0);
            Assert.Equal(output.Capacity, span.Length);
            Assert.Equal(output.FreeCapacity, span.Length);
        }

        [Theory]
        [MemberData(nameof(SizeHints))]
        public void GetSpan_DefaultCtor_WithSizeHint(int sizeHint)
        {
            using var output = new ValueListBuilder<T>();
            Span<T> span = output.GetSpan(sizeHint);
            Assert.True(span.Length > 0);
            Assert.True(span.Length >= sizeHint);
            Assert.Equal(output.FreeCapacity, span.Length);
        }

        [Fact]
        public void GetSpan_InitSizeCtor()
        {
            using var output = new ValueListBuilder<T>(100);
            Span<T> span = output.GetSpan();
            Assert.True(output.Capacity >= 100);
            Assert.Equal(output.Capacity, span.Length);
            Assert.Equal(output.FreeCapacity, span.Length);
        }

        [Theory]
        [MemberData(nameof(SizeHints))]
        public void GetSpan_InitSizeCtor_WithSizeHint(int sizeHint)
        {
            {
                using var output = new ValueListBuilder<T>(256);
                int previousCapacity = output.Capacity;
                Span<T> span = output.GetSpan(sizeHint);
                Assert.True(span.Length >= sizeHint);
                Assert.Equal(output.FreeCapacity, span.Length);
                if (sizeHint <= previousCapacity)
                {
                    Assert.Equal(previousCapacity, output.Capacity);
                }
                else
                {
                    Assert.True(output.Capacity >= previousCapacity * 2);
                }
            }

            {
                using var output = new ValueListBuilder<T>(1000);
                int previousCapacity = output.Capacity;
                Span<T> span = output.GetSpan(sizeHint);
                Assert.True(span.Length >= sizeHint);
                Assert.Equal(output.FreeCapacity, span.Length);
                if (sizeHint <= previousCapacity)
                {
                    Assert.Equal(previousCapacity, output.Capacity);
                }
                else
                {
                    Assert.True(output.Capacity >= previousCapacity * 2);
                }
            }
        }

#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS

        [Fact]
        public void GetMemory_DefaultCtor()
        {
            using var output = new ValueListBuilder<T>();
            _ = output.GetSpan(); // We must trigger the grow with GetSpan() when not using array-backed memory
            Memory<T> memory = output.GetMemory();
            Assert.True(memory.Length > 0);
            Assert.Equal(output.FreeCapacity, memory.Length);
        }

        [Theory]
        [MemberData(nameof(SizeHints))]
        public void GetMemory_DefaultCtor_WithSizeHint(int sizeHint)
        {
            using var output = new ValueListBuilder<T>();
            _ = output.GetSpan(); // We must trigger the grow with GetSpan() when not using array-backed memory
            Memory<T> memory = output.GetMemory(sizeHint);
            Assert.True(memory.Length >= sizeHint);
            Assert.Equal(output.FreeCapacity, memory.Length);
        }

        //[Fact]
        //public void GetMemory_ExceedMaximumBufferSize_WithSmallStartingSize()
        //{
        //    using var output = new ValueListBuilder<T>(256);
        //    Assert.Throws<OutOfMemoryException>(() => output.GetMemory(int.MaxValue));
        //}

        [Fact]
        public void GetMemory_InitSizeCtor()
        {
            using var output = new ValueListBuilder<T>(100);
            Memory<T> memory = output.GetMemory();
            Assert.True(output.Capacity >= 100);
            Assert.Equal(output.FreeCapacity, memory.Length);
        }

        [Theory]
        [MemberData(nameof(SizeHints))]
        public void GetMemory_InitSizeCtor_WithSizeHint(int sizeHint)
        {
            {
                using var output = new ValueListBuilder<T>(256);
                int previousCapacity = output.Capacity;
                Memory<T> memory = output.GetMemory(sizeHint);
                Assert.True(memory.Length >= sizeHint);
                Assert.Equal(output.FreeCapacity, memory.Length);
                if (sizeHint <= previousCapacity)
                {
                    Assert.Equal(previousCapacity, output.Capacity);
                }
                else
                {
                    Assert.True(output.Capacity >= previousCapacity * 2);
                }
            }

            {
                using var output = new ValueListBuilder<T>(1000);
                int previousCapacity = output.Capacity;
                Memory<T> memory = output.GetMemory(sizeHint);
                Assert.True(memory.Length >= sizeHint);
                Assert.Equal(output.FreeCapacity, memory.Length);
                if (sizeHint <= previousCapacity)
                {
                    Assert.Equal(previousCapacity, output.Capacity);
                }
                else
                {
                    Assert.True(output.Capacity >= previousCapacity * 2);
                }
            }
        }

#endif

//// NOTE: InvalidAdvance_Large test is constrained to run on Windows and MacOSX because it causes
////       problems on Linux due to the way deferred memory allocation works. On Linux, the allocation can
////       succeed even if there is not enough memory but then the test may get killed by the OOM killer at the
////       time the memory is accessed which triggers the full memory allocation.
//[PlatformSpecific(TestPlatforms.Windows | TestPlatforms.OSX)]
//[ConditionalFact(typeof(Environment), nameof(Environment.Is64BitProcess))]
//[OuterLoop]
//public void InvalidAdvance_Large()
//{
//    try
//    {
//        {
//            using var output = new ValueListBuilder<T>(2_000_000_000);
//            WriteData(output, 1_000);
//            Assert.Throws<InvalidOperationException>(() => output.Advance(int.MaxValue));
//            Assert.Throws<InvalidOperationException>(() => output.Advance(2_000_000_000 - 1_000 + 1));
//        }
//    }
//    catch (OutOfMemoryException) { }
//}

#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS

        [Fact]
        public void GetMemoryAndSpan()
        {
            // NOTE: This test differs from upstream because the array pool doesn't guarantee that the memory
            // will be cleared and we leave the uncleared memory for performance reasons. So we don't check
            // for default values in the memory and span, we just verify that the memory and span are equal
            // and have the same length.
            {
                var output = new ValueListBuilder<T>();
                try
                {
                    WriteData(ref output, 2);
                    Span<T> span = output.GetSpan();
                    Memory<T> memory = output.GetMemory();
                    Span<T> memorySpan = memory.Span;
                    Assert.True(span.Length > 0);
                    Assert.True(memorySpan.Length > 0);
                    Assert.Equal(span.Length, memorySpan.Length);
                    Assert.True(span.SequenceEqual(memorySpan));
                }
                finally
                {
                    output.Dispose();
                }
            }

            {
                var output = new ValueListBuilder<T>();
                try
                {
                    WriteData(ref output, 2);
                    ReadOnlyMemory<T> writtenSoFarMemory = output.AsMemory();
                    ReadOnlySpan<T> writtenSoFar = output.AsSpan();
                    Assert.True(writtenSoFarMemory.Span.SequenceEqual(writtenSoFar));
                    int previousAvailable = output.FreeCapacity;
                    Span<T> span = output.GetSpan(500);
                    Assert.True(span.Length >= 500);
                    Assert.True(output.FreeCapacity >= 500);
                    Assert.True(output.FreeCapacity > previousAvailable);
                    Assert.Equal(writtenSoFar.Length, output.Length);
                    Memory<T> memory = output.GetMemory();
                    Span<T> memorySpan = memory.Span;
                    Assert.True(memorySpan.Length >= 500);
                    Assert.Equal(span.Length, memorySpan.Length);
                    Assert.True(span.SequenceEqual(memorySpan));
                    memory = output.GetMemory(500);
                    memorySpan = memory.Span;
                    Assert.True(memorySpan.Length >= 500);
                    Assert.Equal(span.Length, memorySpan.Length);
                    Assert.True(span.SequenceEqual(memorySpan));
                }
                finally
                {
                    output.Dispose();
                }
            }
        }

#endif

        [Fact]
        public void GetSpanShouldAtleastDoubleWhenGrowing()
        {
            var output = new ValueListBuilder<T>(256);
            try
            {
                WriteData(ref output, 100);
                int previousAvailable = output.FreeCapacity;

                _ = output.GetSpan(previousAvailable);
                Assert.Equal(previousAvailable, output.FreeCapacity);

                _ = output.GetSpan(previousAvailable + 1);
                Assert.True(output.FreeCapacity >= previousAvailable * 2);
            }
            finally
            {
                output.Dispose();
            }
        }

        [Fact]
        public void GetSpanOnlyGrowsAboveThreshold()
        {
            {
                using var output = new ValueListBuilder<T>();
                _ = output.GetSpan();
                int previousAvailable = output.FreeCapacity;

                for (int i = 0; i < 10; i++)
                {
                    _ = output.GetSpan();
                    Assert.Equal(previousAvailable, output.FreeCapacity);
                }
            }

            {
                using var output = new ValueListBuilder<T>();
                _ = output.GetSpan(10);
                int previousAvailable = output.FreeCapacity;

                for (int i = 0; i < 10; i++)
                {
                    _ = output.GetSpan(previousAvailable);
                    Assert.Equal(previousAvailable, output.FreeCapacity);
                }
            }
        }

        //[Fact]
        //public void InvalidGetMemoryAndSpan()
        //{
        //    var output = new ValueListBuilder<T>();
        //    try
        //    {
        //        WriteData(ref output, 2);
        //        AssertExtensions.Throws<ArgumentException>("sizeHint", () => output.GetSpan(-1));
        //        AssertExtensions.Throws<ArgumentException>("sizeHint", () => output.GetMemory(-1));
        //    }
        //    finally
        //    {
        //        output.Dispose();
        //    }
        //}

#if FEATURE_VALUELISTBUILDER_INCLUDEASMEMORYMETHODS

        [Fact]
        public void MultipleCallsToGetSpan()
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            {
                return;
            }

            using var output = new ValueListBuilder<T>(300);
            Assert.True(MemoryMarshal.TryGetArray(output.GetMemory(), out ArraySegment<T> array));
            GCHandle pinnedArray = GCHandle.Alloc(array.Array, GCHandleType.Pinned);
            try
            {
                int previousAvailable = output.FreeCapacity;
                Assert.True(previousAvailable >= 300);
                Assert.True(output.Capacity >= 300);
                Assert.Equal(previousAvailable, output.Capacity);
                Span<T> span = output.GetSpan();
                Assert.True(span.Length >= previousAvailable);
                Assert.True(span.Length >= 256);
                Span<T> newSpan = output.GetSpan();
                Assert.Equal(span.Length, newSpan.Length);
                Assert.Equal(0, Unsafe.ByteOffset(ref MemoryMarshal.GetReference(span), ref MemoryMarshal.GetReference(newSpan)));
                Assert.Equal(span.Length, output.GetSpan().Length);
            }
            finally
            {
                pinnedArray.Free();
            }
        }

#endif


        internal abstract void WriteData(ref ValueListBuilder<T> bufferWriter, int numBytes);

        public static IEnumerable<object[]> SizeHints
        {
            get
            {
                return new List<object[]>
                {
                    new object[] { 0 },
                    new object[] { 1 },
                    new object[] { 2 },
                    new object[] { 3 },
                    new object[] { 99 },
                    new object[] { 100 },
                    new object[] { 101 },
                    new object[] { 255 },
                    new object[] { 256 },
                    new object[] { 257 },
                    new object[] { 1000 },
                    new object[] { 2000 },
                };
            }
        }

    }
}
