// Based on: https://github.com/dotnet/dotnet/blob/v11.0.100/src/runtime/src/libraries/System.Collections/tests/Generic/List/List.Generic.Tests.AddRange.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using Xunit;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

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
        // Has tests that pass a variably sized TestCollection and MyEnumerable to the AddRange function

        [Theory]
        [MemberData(nameof(EnumerableTestData))]
        public void AddRange(EnumerableType enumerableType, int listLength, int enumerableLength, int numberOfMatchingElements, int numberOfDuplicateElements)
        {
            List<T> source = GenericListFactory(listLength);
            List<T> listBeforeAdd = source.ToList();
            IEnumerable<T> enumerable = CreateEnumerable(enumerableType, source, enumerableLength, numberOfMatchingElements, numberOfDuplicateElements);

            var list = new ValueListBuilder<T>(listLength);
            for (int i = 0; i < listLength; i++)
                list.Add(source[i]);

            list.AddRange(enumerable);

            // Check that the first section of the List is unchanged
            for (int index = 0; index < listLength; index++)
            {
                Assert.Equal(list[index], listBeforeAdd[index]);
            }

            // Check that the added elements are correct
            for (int index = 0; index < enumerableLength; index++)
            {
                Assert.Equal(enumerable.ElementAt(index), list[index + listLength]);
            }
        }

        [Theory]
        [MemberData(nameof(ListTestData))]
        public void AddRange_Span(EnumerableType enumerableType, int listLength, int enumerableLength, int numberOfMatchingElements, int numberOfDuplicateElements)
        {
            List<T> source = GenericListFactory(listLength);
            List<T> listBeforeAdd = source.ToList();
            
            var list = new ValueListBuilder<T>(listLength);
            for (int i = 0; i < listLength; i++)
                list.Add(source[i]);

            Span<T> span = CreateEnumerable(enumerableType, source, enumerableLength, numberOfMatchingElements, numberOfDuplicateElements).ToArray();
            list.AddRange(span);

            // Check that the first section of the List is unchanged
            for (int index = 0; index < listLength; index++)
            {
                Assert.Equal(list[index], listBeforeAdd[index]);
            }

            // Check that the added elements are correct
            for (int i = 0; i < enumerableLength; i++)
            {
                Assert.Equal(span[i], list[i + listLength]);
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void AddRange_NullEnumerable_ThrowsArgumentNullException(int count)
        {
            List<T> source = GenericListFactory(count);
            List<T> listBeforeAdd = source.ToList();
            var list = new ValueListBuilder<T>(count);
            for (int i = 0; i < count; i++)
                list.Add(source[i]);

            bool success = false;
            try
            {
                list.AddRange((IEnumerable<T>)null!);
            }
            catch (ArgumentNullException)
            {
                // Pass
                success = true;
            }
            catch (Exception ex)
            {
                if (!success)
                    Assert.Fail($"Expected exception: ArgumentNullException, but was {ex.GetType()}");
            }
            if (!success)
            {
                Assert.Fail("Expected exception: ArgumentNullException, but was not thrown");
            }

            Assert.Equal(listBeforeAdd, list.AsSpan().ToArray());
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(4, 0)]
        [InlineData(4, 2)]
        [InlineData(4, 4)]
        [InlineData(8, 0)]
        [InlineData(8, 4)]
        [InlineData(8, 8)]
        public void AddRange_Overlapping(int listLength, int sourceIndex)
        {
            var list = new ValueListBuilder<T>(listLength);
            try
            {
                WriteData(ref list, listLength);

                T[] original = list.AsSpan().ToArray();
                int sourceLength = listLength - sourceIndex;

                T[] source = original.AsSpan(sourceIndex, sourceLength).ToArray();

                var expected = new List<T>(original);
                expected.AddRange(source);

                list.AddRange(list.AsSpan().Slice(sourceIndex, sourceLength));

                Assert.Equal(expected.ToArray(), list.AsSpan().ToArray());
            }
            finally
            {
                list.Dispose();
            }
        }

        [Fact]
        public void AddRange_CollectionWithLargeCount_ThrowsOverflowException()
        {
            var list = new ValueListBuilder<T>(1);
            WriteData(ref list, count: 1);
            ICollection<T> collection = new CollectionWithLargeCount();

            bool success = false;
            try
            {
                list.AddRange(collection);
            }
            catch (OverflowException)
            {
                success = true;
            }
            catch (Exception ex)
            {
                if (!success)
                    Assert.Fail($"Expected exception: OverflowException, but was {ex.GetType()}");
            }
            if (!success)
            {
                Assert.Fail("Expected exception: OverflowException, but was not thrown");
            }
        }

        private class CollectionWithLargeCount : ICollection<T>
        {
            public int Count => int.MaxValue;

            public bool IsReadOnly => throw new NotImplementedException();
            public void Add(T item) => throw new NotImplementedException();
            public void Clear() => throw new NotImplementedException();
            public bool Contains(T item) => throw new NotImplementedException();
            public void CopyTo(T[] array, int arrayIndex) => throw new NotImplementedException();
            public IEnumerator<T> GetEnumerator() => throw new NotImplementedException();
            public bool Remove(T item) => throw new NotImplementedException();
            IEnumerator IEnumerable.GetEnumerator() => throw new NotImplementedException();
        }
    }
}
