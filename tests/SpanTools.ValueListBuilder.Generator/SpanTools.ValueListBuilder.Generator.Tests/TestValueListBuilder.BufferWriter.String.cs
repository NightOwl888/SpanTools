// Based on: https://github.com/dotnet/runtime/blob/v10.0.16/src/libraries/System.Memory/tests/ArrayBufferWriter/ArrayBufferWriterTests.String.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to 

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

#if FEATURE_NAMESPACE_MYNAMESPACE
using MyNamespace;
#elif FEATURE_NAMESPACE_LUCENENET
using Lucene.Net;
#elif FEATURE_NAMESPACE_GLOBAL
// Global namespace
#endif

namespace SpanTools.Generator.Tests
{
    public class TestValueListBuilder_BufferWriter_String : TestValueListBuilder_BufferWriter<string>
    {
        internal override void WriteData(ref ValueListBuilder<string> bufferWriter, int numStrings)
        {
            Span<string> outputSpan = bufferWriter.GetSpan(numStrings);
            Debug.Assert(outputSpan.Length >= numStrings);
            var random = new Random(42);

            var data = new string[numStrings];

            for (int i = 0; i < numStrings; i++)
            {
                int length = random.Next(5, 10);
                data[i] = GetRandomString(random, length, 32, 127);
            }

            data.CopyTo(outputSpan);

            bufferWriter.Advance(numStrings);
        }

        private static string GetRandomString(Random r, int length, int minCodePoint, int maxCodePoint)
        {
            StringBuilder sb = new StringBuilder(length);
            while (length-- != 0)
            {
                sb.Append((char)r.Next(minCodePoint, maxCodePoint));
            }
            return sb.ToString();
        }
    }
}
