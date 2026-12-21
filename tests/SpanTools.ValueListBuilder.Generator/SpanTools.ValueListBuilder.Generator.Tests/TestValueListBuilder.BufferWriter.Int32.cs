// Based on: https://github.com/dotnet/runtime/blob/v10.0.16/src/libraries/System.Memory/tests/ArrayBufferWriter/ArrayBufferWriterTests.Byte.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to 

using System;
using System.Buffers;
using System.Collections.Generic;
using Xunit;
using System.Runtime.InteropServices;

using System.Runtime.CompilerServices;


#if FEATURE_NAMESPACE_MYNAMESPACE
using MyNamespace;
#elif FEATURE_NAMESPACE_LUCENENET
using Lucene.Net;
#elif FEATURE_NAMESPACE_GLOBAL
// Global namespace
#endif

namespace SpanTools.Generator.Tests
{
    public class TestValueListBuilder_BufferWriter_Int32 : TestValueListBuilder_BufferWriter<int>
    {
        internal override void WriteData(ref ValueListBuilder<int> bufferWriter, int numInts)
        {
            Span<int> outputSpan = bufferWriter.GetSpan(numInts);
            Assert.True(outputSpan.Length >= numInts);
            var random = new Random(42);

            var data = new int[numInts];
            for (int i = 0; i < numInts; i++)
            {
                data[i] = random.Next();
            }
            data.CopyTo(outputSpan);

            bufferWriter.Advance(numInts);
        }

        [Fact]
        public void Advance_StackAllocated()
        {
            Span<int> scratchBuffer = stackalloc int[16];
            ValueListBuilder<int> output = new ValueListBuilder<int>(scratchBuffer);
            try
            {
                Assert.Equal(16, output.Capacity);
                Assert.Equal(0, output.Length);

                WriteData(ref output, 16);

                Assert.Equal(16, output.Length);
                Assert.Equal(0, output.FreeCapacity);

                ReadOnlySpan<int> written = output.AsSpan();

                for (int i = 0; i < 16; i++)
                {
                    Assert.Equal(written[i], output[i]);
                }

                // The stack-backed buffer is full. This must trigger growth.
                Span<int> span = output.GetSpan(1);

                Assert.True(output.Capacity > 16);
                Assert.True(span.Length >= 1);
                Assert.Equal(16, output.Length);

                WriteData(ref output, 1);

                Assert.Equal(17, output.Length);

                // Verify that growth preserved the original contents.
                ReadOnlySpan<int> grown = output.AsSpan();

                Assert.True(written.SequenceEqual(grown.Slice(0, 16)));
            }
            finally
            {
                output.Dispose();
            }
        }

        [Fact]
        public void GetSpan_StackAllocated()
        {
            Span<int> scratchBuffer = stackalloc int[16];
            ValueListBuilder<int> output = new ValueListBuilder<int>(scratchBuffer);
            try
            {
                Span<int> span = output.GetSpan(8);

                Assert.Equal(16, span.Length);
                Assert.Equal(16, output.Capacity);
                Assert.Equal(0, output.Length);

                WriteData(ref output, 8);

                Assert.Equal(8, output.Length);
                Assert.Equal(8, output.FreeCapacity);

                // The remaining capacity is sufficient, so this must not grow.
                span = output.GetSpan(8);

                Assert.Equal(8, span.Length);
                Assert.Equal(16, output.Capacity);
                Assert.Equal(8, output.Length);
            }
            finally
            {
                output.Dispose();
            }
        }

        [Fact]
        public void MultipleCallsToGetSpan_StackAllocated()
        {
            Span<int> scratchBuffer = stackalloc int[300];
            ValueListBuilder<int> output = new ValueListBuilder<int>(scratchBuffer);
            try
            {
                int previousAvailable = output.FreeCapacity;
                Assert.Equal(300, previousAvailable);
                Assert.Equal(300, output.Capacity);

                Span<int> span = output.GetSpan();

                Assert.Equal(previousAvailable, span.Length);

                Span<int> newSpan = output.GetSpan();

                Assert.Equal(span.Length, newSpan.Length);

                Assert.Equal(
                    0,
                    Unsafe.ByteOffset(
                        ref MemoryMarshal.GetReference(span),
                        ref MemoryMarshal.GetReference(newSpan)));

                Assert.Equal(span.Length, output.GetSpan().Length);
                Assert.Equal(300, output.Capacity);
            }
            finally
            {
                output.Dispose();
            }
        }
    }
}
