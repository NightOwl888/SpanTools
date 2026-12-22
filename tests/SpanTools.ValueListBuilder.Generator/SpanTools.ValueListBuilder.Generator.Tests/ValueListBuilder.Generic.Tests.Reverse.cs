// Based on: 
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Based on: https://github.com/dotnet/dotnet/blob/v11.0.100/src/runtime/src/libraries/System.Collections/tests/Generic/List/List.Generic.Tests.Reverse.cs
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
    public partial class ValueListBuilder_Generic_Tests<T>
    {
        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse(int listLength)
        {
            var list = new ValueListBuilder<T>(listLength);
            var listBefore = new ValueListBuilder<T>(listLength);
            try
            {
                Test_Reverse(ref list, ref listBefore, listLength);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        internal virtual void Test_Reverse(ref ValueListBuilder<T> list, ref ValueListBuilder<T> listBefore, int listLength)
        {
            WriteData(ref list, listLength);
            listBefore.Append(list.AsSpan());

            list.Reverse();

            for (int i = 0; i < listBefore.Length; i++)
            {
                Assert.Equal(list[i], listBefore[listBefore.Length - (i + 1)]); //"Expect them to be the same."
            }
        }

        [Theory]
        [InlineData(10, 0, 10)]
        [InlineData(10, 3, 3)]
        [InlineData(10, 10, 0)]
        [InlineData(10, 5, 5)]
        [InlineData(10, 0, 5)]
        [InlineData(10, 1, 9)]
        [InlineData(10, 9, 1)]
        [InlineData(10, 2, 8)]
        [InlineData(10, 8, 2)]
        public void Reverse_int_int(int listLength, int index, int count)
        {
            var list = new ValueListBuilder<T>(listLength);
            var listBefore = new ValueListBuilder<T>(listLength);
            try
            {
                Test_Reverse_int_int(ref list, ref listBefore, listLength, index, count);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        internal virtual void Test_Reverse_int_int(ref ValueListBuilder<T> list, ref ValueListBuilder<T> listBefore, int listLength, int index, int count)
        {
            WriteData(ref list, listLength);
            listBefore.Append(list.AsSpan());

            list.Reverse(index, count);

            for (int i = 0; i < index; i++)
            {
                Assert.Equal(list[i], listBefore[i]); //"Expect them to be the same."
            }

            int j = 0;
            for (int i = index; i < index + count; i++)
            {
                Assert.Equal(list[i], listBefore[index + count - (j + 1)]); //"Expect them to be the same."
                j++;
            }

            for (int i = index + count; i < listBefore.Length; i++)
            {
                Assert.Equal(list[i], listBefore[i]); //"Expect them to be the same."
            }
        }

        [Theory]
        [InlineData(10, 3, 3)]
        [InlineData(10, 0, 10)]
        [InlineData(10, 10, 0)]
        [InlineData(10, 5, 5)]
        [InlineData(10, 0, 5)]
        [InlineData(10, 1, 9)]
        [InlineData(10, 9, 1)]
        [InlineData(10, 2, 8)]
        [InlineData(10, 8, 2)]
        public void Reverse_RepeatedValues(int listLength, int index, int count)
        {
            var list = new ValueListBuilder<T>(listLength);
            var listBefore = new ValueListBuilder<T>(listLength);
            try
            {
                Test_Reverse_RepeatedValues(ref list, ref listBefore, listLength, index, count);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        internal virtual void Test_Reverse_RepeatedValues(ref ValueListBuilder<T> list, ref ValueListBuilder<T> listBefore, int listLength, int index, int count)
        {
            WriteData(ref list, listLength);
            for (int i = 1; i < listLength; i++)
                list.Append(list[0]);
            listBefore.Append(list.AsSpan());

            list.Reverse(index, count);

            for (int i = 0; i < index; i++)
            {
                Assert.Equal(list[i], listBefore[i]); //"Expect them to be the same."
            }

            int j = 0;
            for (int i = index; i < index + count; i++)
            {
                Assert.Equal(list[i], listBefore[index + count - (j + 1)]); //"Expect them to be the same."
                j++;
            }

            for (int i = index + count; i < listBefore.Length; i++)
            {
                Assert.Equal(list[i], listBefore[i]); //"Expect them to be the same."
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse_InvalidParameters(int listLength)
        {
            if (listLength % 2 != 0)
                listLength++;
            var list = new ValueListBuilder<T>(listLength);
            try
            {
                Test_Reverse_InvalidParameters(ref list, listLength);
            }
            finally
            {
                list.Dispose();
            }
        }

        internal virtual void Test_Reverse_InvalidParameters(ref ValueListBuilder<T> list, int listLength)
        {
            WriteData(ref list, listLength);
            Tuple<int, int>[] InvalidParameters = new Tuple<int, int>[]
            {
                Tuple.Create(listLength     ,1             ),
                Tuple.Create(listLength+1   ,0             ),
                Tuple.Create(listLength+1   ,1             ),
                Tuple.Create(listLength     ,2             ),
                Tuple.Create(listLength/2   ,listLength/2+1),
                Tuple.Create(listLength-1   ,2             ),
                Tuple.Create(listLength-2   ,3             ),
                Tuple.Create(1              ,listLength    ),
                Tuple.Create(0              ,listLength+1  ),
                Tuple.Create(1              ,listLength+1  ),
                Tuple.Create(2              ,listLength    ),
                Tuple.Create(listLength/2+1 ,listLength/2  ),
                Tuple.Create(2              ,listLength-1  ),
                Tuple.Create(3              ,listLength-2  ),
            };

            foreach (Tuple<int, int> invalidSet in InvalidParameters)
            {
                if (invalidSet.Item1 >= 0 && invalidSet.Item2 >= 0)
                    AssertReverseThrowsArgumentException(ref list, invalidSet.Item1, invalidSet.Item2);
            }
        }

        private static void AssertReverseThrowsArgumentException(ref ValueListBuilder<T> list, int index, int count)
        {
            try
            {
                list.Reverse(index, count);
            }
            catch (ArgumentException)
            {
                return; // Pass
            }

            Assert.Fail($"Expected ArgumentException for index={index}, count={count}.");
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse_NegativeParameters(int listLength)
        {
            if (listLength % 2 != 0)
                listLength++;
            var list = new ValueListBuilder<T>(listLength);
            try
            {
                Test_Reverse_NegativeParameters(ref list, listLength);
            }
            finally
            {
                list.Dispose();
            }
        }

        internal virtual void Test_Reverse_NegativeParameters(ref ValueListBuilder<T> list, int listLength)
        {
            WriteData(ref list, listLength);

            Tuple<int, int>[] InvalidParameters = new Tuple<int, int>[]
            {
                Tuple.Create(-1,-1),
                Tuple.Create(-1, 0),
                Tuple.Create(-1, 1),
                Tuple.Create(-1, 2),
                Tuple.Create(0 ,-1),
                Tuple.Create(1 ,-1),
                Tuple.Create(2 ,-1),
            };

            foreach (Tuple<int, int> invalidSet in InvalidParameters)
            {
                AssertReverseThrowsArgumentOutOfRangeException(ref list, invalidSet.Item1, invalidSet.Item2);
            }
        }

        private void AssertReverseThrowsArgumentOutOfRangeException(ref ValueListBuilder<T> list, int index, int count)
        {
            try
            {
                list.Reverse(index, count);
            }
            catch (ArgumentOutOfRangeException)
            {
                return; // Pass
            }

            Assert.Fail($"Expected ArgumentOutOfRangeException for index={index}, count={count}.");
        }
    }

    public partial class ValueListBuilder_Generic_Tests_int : ValueListBuilder_Generic_Tests<int>
    {
        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse_StackAllocated(int listLength)
        {
            var list = new ValueListBuilder<int>(stackalloc int[listLength]);
            var listBefore = new ValueListBuilder<int>(stackalloc int[listLength]);
            try
            {
                Test_Reverse(ref list, ref listBefore, listLength);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        [Theory]
        [InlineData(10, 0, 10)]
        [InlineData(10, 3, 3)]
        [InlineData(10, 10, 0)]
        [InlineData(10, 5, 5)]
        [InlineData(10, 0, 5)]
        [InlineData(10, 1, 9)]
        [InlineData(10, 9, 1)]
        [InlineData(10, 2, 8)]
        [InlineData(10, 8, 2)]
        public void Reverse_int_int_StackAllocated(int listLength, int index, int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[listLength]);
            var listBefore = new ValueListBuilder<int>(stackalloc int[listLength]);
            try
            {
                Test_Reverse_int_int(ref list, ref listBefore, listLength, index, count);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        [Theory]
        [InlineData(10, 3, 3)]
        [InlineData(10, 0, 10)]
        [InlineData(10, 10, 0)]
        [InlineData(10, 5, 5)]
        [InlineData(10, 0, 5)]
        [InlineData(10, 1, 9)]
        [InlineData(10, 9, 1)]
        [InlineData(10, 2, 8)]
        [InlineData(10, 8, 2)]
        public void Reverse_RepeatedValues_StackAllocated(int listLength, int index, int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[listLength]);
            var listBefore = new ValueListBuilder<int>(stackalloc int[listLength]);
            try
            {
                Test_Reverse_RepeatedValues(ref list, ref listBefore, listLength, index, count);
            }
            finally
            {
                list.Dispose();
                listBefore.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse_InvalidParameters_StackAllocated(int listLength)
        {
            if (listLength % 2 != 0)
                listLength++;
            var list = new ValueListBuilder<int>(stackalloc int[listLength]);
            try
            {
                Test_Reverse_InvalidParameters(ref list, listLength);
            }
            finally
            {
                list.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Reverse_NegativeParameters_StackAllocated(int listLength)
        {
            if (listLength % 2 != 0)
                listLength++;
            var list = new ValueListBuilder<int>(stackalloc int[listLength]);
            try
            {
                Test_Reverse_NegativeParameters(ref list, listLength);
            }
            finally
            {
                list.Dispose();
            }
        }

    }
}
