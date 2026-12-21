// Based on: https://github.com/dotnet/runtime/blob/v10.0.16/src/libraries/System.Memory/tests/ArrayBufferWriter/ArrayBufferWriterTests.Char.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to 

using System;
using System.Collections.Generic;
using System.Diagnostics;

#if FEATURE_NAMESPACE_MYNAMESPACE
using MyNamespace;
#elif FEATURE_NAMESPACE_LUCENENET
using Lucene.Net;
#elif FEATURE_NAMESPACE_GLOBAL
// Global namespace
#endif

namespace SpanTools.Generator.Tests
{
    public class TestValueListBuilder_BufferWriter_Char : TestValueListBuilder_BufferWriter<char>
    {
        internal override void WriteData(ref ValueListBuilder<char> bufferWriter, int numChars)
        {
            Span<char> outputSpan = bufferWriter.GetSpan(numChars);
            Debug.Assert(outputSpan.Length >= numChars);
            var random = new Random(42);

            var data = new char[numChars];

            for (int i = 0; i < numChars; i++)
            {
                data[i] = (char)random.Next(0, char.MaxValue);
            }

            data.CopyTo(outputSpan);

            bufferWriter.Advance(numChars);
        }
    }
}
