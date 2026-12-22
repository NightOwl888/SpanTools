// Based on: https://github.com/dotnet/dotnet/blob/v11.0.100/src/runtime/src/libraries/System.Collections/tests/Generic/List/List.Generic.Tests.Sort.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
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
        #region Helper Methods

        public static IEnumerable<object[]> ValidCollectionSizes()
        {
            yield return new object[] { 0 };
            yield return new object[] { 1 };
            yield return new object[] { 75 };
        }

        public static IEnumerable<object[]> ValidCollectionSizes_GreaterThanOne()
        {
            yield return new object[] { 2 };
            yield return new object[] { 20 };
        }

        #endregion Helper Methods

        #region Sort

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_WithoutDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
            //List<T> list = GenericListFactory(count);
            //IComparer<T> comparer = Comparer<T>.Default;
            //list.Sort();
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(comparer.Compare(list[i], list[i + 1]) < 0);
            //});
        }

        internal virtual void Test_Sort_WithoutDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            IComparer<T> comparer = Comparer<T>.Default;
            list.Sort();
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(comparer.Compare(list[i], list[i + 1]) < 0);
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_WithDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }

            //List<T> list = GenericListFactory(count);
            //list.Add(list[0]);
            //SCG.IComparer<T> comparer = Comparer<T>.Default;
            //list.Sort();
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(comparer.Compare(list[i], list[i + 1]) <= 0);
            //});
        }

        internal virtual void Test_Sort_WithDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            list.Append(list[0]);
            IComparer<T> comparer = Comparer<T>.Default;
            list.Sort();
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(comparer.Compare(list[i], list[i + 1]) <= 0);
            }
        }

        #endregion

        #region Sort(IComparer)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_IComparer_WithoutDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_IComparer_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }

            //List<T> list = GenericListFactory(count);
            //SCG.IComparer<T> comparer = GetIComparer();
            //list.Sort(comparer);
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(comparer.Compare(list[i], list[i + 1]) < 0);
            //});
        }

        internal virtual void Test_Sort_IComparer_WithoutDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            IComparer<T> comparer = GetIComparer();
            list.Sort(comparer);
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(comparer.Compare(list[i], list[i + 1]) < 0);
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_IComparer_WithDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_IComparer_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }

            //List<T> list = GenericListFactory(count);
            //list.Add(list[0]);
            //SCG.IComparer<T> comparer = GetIComparer();
            //list.Sort(comparer);
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(comparer.Compare(list[i], list[i + 1]) <= 0);
            //});
        }

        internal virtual void Test_Sort_IComparer_WithDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            list.Append(list[0]);
            IComparer<T> comparer = GetIComparer();
            list.Sort(comparer);
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(comparer.Compare(list[i], list[i + 1]) <= 0);
            }
        }

        #endregion Sort(IComparer)

        #region Sort(Comparison)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_Comparison_WithoutDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_Comparison_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }

            //List<T> list = GenericListFactory(count);
            //SCG.IComparer<T> iComparer = GetIComparer();
            //Comparison<T> comparer = ((T first, T second) => { return iComparer.Compare(first, second); });
            //list.Sort(comparer);
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(iComparer.Compare(list[i], list[i + 1]) < 0);
            //});
        }

        internal virtual void Test_Sort_Comparison_WithoutDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            IComparer<T> iComparer = GetIComparer();
            Comparison<T> comparer = ((T first, T second) => { return iComparer.Compare(first, second); });
            list.Sort(comparer);
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(iComparer.Compare(list[i], list[i + 1]) <= 0);
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_Comparison_WithDuplicates(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_Comparison_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }

            //List<T> list = GenericListFactory(count);
            //list.Add(list[0]);
            //SCG.IComparer<T> iComparer = GetIComparer();
            //Comparison<T> comparer = ((T first, T second) => { return iComparer.Compare(first, second); });
            //list.Sort(comparer);
            //Assert.All(Enumerable.Range(0, count - 2), i =>
            //{
            //    Assert.True(iComparer.Compare(list[i], list[i + 1]) <= 0);
            //});
        }

        internal virtual void Test_Sort_Comparison_WithDuplicates(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            list.Append(list[0]);
            IComparer<T> iComparer = GetIComparer();
            Comparison<T> comparer = ((T first, T second) => { return iComparer.Compare(first, second); });
            list.Sort(comparer);
            for (int i = 0; i < count - 2; i++)
            {
                Assert.True(iComparer.Compare(list[i], list[i + 1]) <= 0);
            }
        }

        #endregion Sort(Comparison)

        #region Sort(int, int, IComparer<T>)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_intintIComparer_WithoutDuplicates(int count)
        {
            var unsortedList = new ValueListBuilder<T>(count);
            try
            {
                WriteData(ref unsortedList, count);
                IComparer<T> comparer = GetIComparer();
                for (int startIndex = 0; startIndex < count - 2; startIndex++)
                    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
                    {
                        var list = new ValueListBuilder<T>(count);
                        try
                        {
                            for (int i = 0; i < count; i++)
                                list.Append(unsortedList[i]);
                            Test_Sort_intintIComparer_WithoutDuplicates(ref list, startIndex, sortCount, comparer);
                        }
                        finally
                        {
                            list.Dispose();
                        }
                    }
            }
            finally
            {
                unsortedList.Dispose();
            }


            //var unsortedList = new ValueListBuilder<T>(count);
            //try
            //{
            //    Test_Sort_intintIComparer_WithoutDuplicates(ref list, count);
            //}
            //finally
            //{
            //    list.Dispose();
            //}

            //List<T> unsortedList = GenericListFactory(count);
            //SCG.IComparer<T> comparer = GetIComparer();
            //for (int startIndex = 0; startIndex < count - 2; startIndex++)
            //    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
            //    {
            //        List<T> list = new List<T>(unsortedList);
            //        list.Sort(startIndex, sortCount + 1, comparer);
            //        for (int i = startIndex; i < sortCount; i++)
            //            Assert.InRange(comparer.Compare(list[i], list[i + 1]), int.MinValue, 0);
            //    }
        }

        //internal virtual void Test_Sort_intintIComparer_WithoutDuplicates(ref ValueListBuilder<T> unsortedList, int count)
        //{
        //    IComparer<T> comparer = GetIComparer();
        //    for (int startIndex = 0; startIndex < count - 2; startIndex++)
        //        for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
        //        {
        //            List<T> list = new List<T>(unsortedList.Length);
        //            for (int i = 0; i < unsortedList.Length; i++)
        //                list.Add(unsortedList[i]);
        //            list.Sort(startIndex, sortCount + 1, comparer);
        //            for (int i = startIndex; i < sortCount; i++)
        //                Assert.InRange(comparer.Compare(list[i], list[i + 1]), int.MinValue, 0);
        //        }
        //}

        internal virtual void Test_Sort_intintIComparer_WithoutDuplicates(ref ValueListBuilder<T> list, int startIndex, int sortCount, IComparer<T> comparer)
        {
            //IComparer<T> comparer = GetIComparer();
            //for (int startIndex = 0; startIndex < count - 2; startIndex++)
            //    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
            //    {
            //        List<T> list = new List<T>(unsortedList.Length);
            //        for (int i = 0; i < unsortedList.Length; i++)
            //            list.Add(unsortedList[i]);
                    list.Sort(startIndex, sortCount + 1, comparer);
                    for (int i = startIndex; i < sortCount; i++)
                        Assert.InRange(comparer.Compare(list[i], list[i + 1]), int.MinValue, 0);
                //}
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_intintIComparer_WithDuplicates(int count)
        {
            var unsortedList = new ValueListBuilder<T>(count);
            try
            {
                WriteData(ref unsortedList, count);
                IComparer<T> comparer = GetIComparer();
                unsortedList.Append(unsortedList[0]);
                for (int startIndex = 0; startIndex < count - 2; startIndex++)
                    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
                    {
                        var list = new ValueListBuilder<T>(count);
                        try
                        {
                            for (int i = 0; i < count; i++)
                                list.Append(unsortedList[i]);
                            Test_Sort_intintIComparer_WithDuplicates(ref list, startIndex, sortCount, comparer);
                        }
                        finally
                        {
                            list.Dispose();
                        }
                    }
            }
            finally
            {
                unsortedList.Dispose();
            }

            //List<T> unsortedList = GenericListFactory(count);
            //SCG.IComparer<T> comparer = GetIComparer();
            //unsortedList.Add(unsortedList[0]);
            //for (int startIndex = 0; startIndex < count - 2; startIndex++)
            //    for (int sortCount = 2; sortCount < count - startIndex; sortCount++)
            //    {
            //        List<T> list = new List<T>(unsortedList);
            //        list.Sort(startIndex, sortCount + 1, comparer);
            //        for (int i = startIndex; i < sortCount; i++)
            //            Assert.InRange(comparer.Compare(list[i], list[i + 1]), int.MinValue, 1);
            //    }
        }

        internal virtual void Test_Sort_intintIComparer_WithDuplicates(ref ValueListBuilder<T> list, int startIndex, int sortCount, IComparer<T> comparer)
        {
            list.Sort(startIndex, sortCount + 1, comparer);
            for (int i = startIndex; i < sortCount; i++)
                Assert.InRange(comparer.Compare(list[i], list[i + 1]), int.MinValue, 1);
        }

        //[Theory]
        //[MemberData(nameof(ValidCollectionSizes))]
        //public void Sort_intintIComparer_NegativeRange_ThrowsArgumentOutOfRangeException(int count)
        //{
        //    List<T> list = GenericListFactory(count);
        //    Tuple<int, int>[] InvalidParameters = new Tuple<int, int>[]
        //    {
        //        Tuple.Create(-1,-1),
        //        Tuple.Create(-1, 0),
        //        Tuple.Create(-1, 1),
        //        Tuple.Create(-1, 2),
        //        Tuple.Create(-2, 0),
        //        Tuple.Create(int.MinValue, 0),
        //        Tuple.Create(0 ,-1),
        //        Tuple.Create(0 ,-2),
        //        Tuple.Create(0 , int.MinValue),
        //        Tuple.Create(1 ,-1),
        //        Tuple.Create(2 ,-1),
        //    };

        //    Assert.All(InvalidParameters, invalidSet =>
        //    {
        //        Assert.Throws<ArgumentOutOfRangeException>(() => list.Sort(invalidSet.Item1, invalidSet.Item2, GetIComparer()));
        //    });
        //}

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Sort_intintIComparer_NegativeRange_ThrowsArgumentOutOfRangeException(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_intintIComparer_NegativeRange_ThrowsArgumentOutOfRangeException(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        internal virtual void Test_Sort_intintIComparer_NegativeRange_ThrowsArgumentOutOfRangeException(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            Tuple<int, int>[] InvalidParameters = new Tuple<int, int>[]
            {
                Tuple.Create(-1,-1),
                Tuple.Create(-1, 0),
                Tuple.Create(-1, 1),
                Tuple.Create(-1, 2),
                Tuple.Create(-2, 0),
                Tuple.Create(int.MinValue, 0),
                Tuple.Create(0 ,-1),
                Tuple.Create(0 ,-2),
                Tuple.Create(0 , int.MinValue),
                Tuple.Create(1 ,-1),
                Tuple.Create(2 ,-1),
            };

            IComparer<T> comparer = GetIComparer();
            foreach (Tuple<int, int> invalidSet in InvalidParameters)
            {
                AssertSortThrowsArgumentOutOfRangeException(ref list, invalidSet.Item1, invalidSet.Item2, comparer);
            }
        }

        private static void AssertSortThrowsArgumentOutOfRangeException(ref ValueListBuilder<T> list, int index, int count, IComparer<T> comparer)
        {
            try
            {
                list.Sort(index, count, comparer);
            }
            catch (ArgumentOutOfRangeException)
            {
                return; // Pass
            }

            Assert.Fail($"Expected ArgumentOutOfRangeException for index={index}, count={count}.");
        }

        //[Theory]
        //[MemberData(nameof(ValidCollectionSizes))]
        //public void Sort_intintIComparer_InvalidRange_ThrowsArgumentException(int count)
        //{
        //    List<T> list = GenericListFactory(count);
        //    Tuple<int, int>[] InvalidParameters = new Tuple<int, int>[]
        //    {
        //        Tuple.Create(count, 1),
        //        Tuple.Create(count + 1, 0),
        //        Tuple.Create(int.MaxValue, 0),
        //    };

        //    Assert.All(InvalidParameters, invalidSet =>
        //    {
        //        AssertExtensions.Throws<ArgumentException>(null, () => list.Sort(invalidSet.Item1, invalidSet.Item2, GetIComparer()));
        //    });
        //}

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Sort_intintIComparer_InvalidRange_ThrowsArgumentException(int count)
        {
            var list = new ValueListBuilder<T>(count);
            try
            {
                Test_Sort_intintIComparer_InvalidRange_ThrowsArgumentException(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        internal virtual void Test_Sort_intintIComparer_InvalidRange_ThrowsArgumentException(ref ValueListBuilder<T> list, int count)
        {
            WriteData(ref list, count);
            Tuple<int, int>[] InvalidParameters =
            {
                Tuple.Create(count, 1),
                Tuple.Create(count + 1, 0),
                Tuple.Create(int.MaxValue, 0),
            };

            IComparer<T> comparer = GetIComparer();
            foreach (Tuple<int, int> invalidSet in InvalidParameters)
            {
                AssertSortThrowsArgumentException(ref list, invalidSet.Item1, invalidSet.Item2, comparer);
            }
        }

        private static void AssertSortThrowsArgumentException(ref ValueListBuilder<T> list, int index, int count, IComparer<T> comparer)
        {
            try
            {
                list.Sort(index, count, comparer);
            }
            catch (ArgumentException exception)
            {
                Assert.IsType<ArgumentException>(exception);
                return; // Pass
            }

            Assert.Fail($"Expected ArgumentException for index={index}, count={count}.");
        }

        #endregion Sort(int, int, IComparer<T>)
    }

    public partial class ValueListBuilder_Generic_Tests_int : ValueListBuilder_Generic_Tests<int>
    {
        #region Sort (StackAllocated)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_WithoutDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_WithDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        #endregion Sort (StackAllocated)

        #region Sort(IComparer) (StackAllocated)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_IComparer_WithoutDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_IComparer_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_IComparer_WithDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(count);
            try
            {
                Test_Sort_IComparer_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        #endregion Sort(IComparer (StackAllocated)

        #region Sort(Comparison) (StackAllocated)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_Comparison_WithoutDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_Comparison_WithoutDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }


        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_Comparison_WithDuplicates_StackAllocated(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_Comparison_WithDuplicates(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        #endregion Sort(Comparison) (StackAllocated)

        #region Sort(int, int, IComparer<T>) (StackAllocated)

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_intintIComparer_WithoutDuplicates_StackAllocated(int count)
        {
            var unsortedList = new ValueListBuilder<int>(stackalloc int[count]);
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                WriteData(ref unsortedList, count);
                IComparer<int> comparer = GetIComparer();
                for (int startIndex = 0; startIndex < count - 2; startIndex++)
                    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
                    {
                        for (int i = 0; i < count; i++)
                            list.Append(unsortedList[i]);
                        Test_Sort_intintIComparer_WithoutDuplicates(ref list, startIndex, sortCount, comparer);
                    }
            }
            finally
            {
                unsortedList.Dispose();
                list.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes_GreaterThanOne))]
        public void Sort_intintIComparer_WithDuplicates_StackAllocated(int count)
        {
            var unsortedList = new ValueListBuilder<int>(stackalloc int[count]);
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                WriteData(ref unsortedList, count);
                IComparer<int> comparer = GetIComparer();
                unsortedList.Append(unsortedList[0]);
                for (int startIndex = 0; startIndex < count - 2; startIndex++)
                    for (int sortCount = 1; sortCount < count - startIndex; sortCount++)
                    {
                        for (int i = 0; i < count; i++)
                            list.Append(unsortedList[i]);
                        Test_Sort_intintIComparer_WithDuplicates(ref list, startIndex, sortCount, comparer);
                    }
            }
            finally
            {
                unsortedList.Dispose();
                list.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Sort_intintIComparer_NegativeRange_StackAllocated_ThrowsArgumentOutOfRangeException(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_intintIComparer_NegativeRange_ThrowsArgumentOutOfRangeException(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }


        [Theory]
        [MemberData(nameof(ValidCollectionSizes))]
        public void Sort_intintIComparer_InvalidRange_StackAllocated_ThrowsArgumentException(int count)
        {
            var list = new ValueListBuilder<int>(stackalloc int[count]);
            try
            {
                Test_Sort_intintIComparer_InvalidRange_ThrowsArgumentException(ref list, count);
            }
            finally
            {
                list.Dispose();
            }
        }

        #endregion Sort(int, int, IComparer<T>) (StackAllocated)
    }

}
