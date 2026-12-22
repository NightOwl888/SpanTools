// Based on: https://github.com/dotnet/dotnet/blob/v11.0.100/src/runtime/src/libraries/System.Collections/tests/Generic/List/List.Generic.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;

namespace SpanTools.Generator.Tests
{
    public class ValueListBuilder_Generic_Tests_string : ValueListBuilder_Generic_Tests<string>
    {
        protected override string CreateT(int seed)
        {
            int stringLength = seed % 10 + 5;
            Random rand = new Random(seed);
            byte[] bytes = new byte[stringLength];
            rand.NextBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }

    public partial class ValueListBuilder_Generic_Tests_int : ValueListBuilder_Generic_Tests<int>
    {
        protected override int CreateT(int seed)
        {
            Random rand = new Random(seed);
            return rand.Next();
        }
    }
}
