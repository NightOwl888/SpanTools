// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using Xunit;
using System.Diagnostics;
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
    public abstract partial class ValueListBuilder_Generic_Tests<T> : TestBase<T>
        where T : IEquatable<T>
    {
        protected virtual IEnumerable<T> InvalidValues => Array.Empty<T>();

        /// <summary>
        /// Creates an instance of an List{T} that can be used for testing.
        /// </summary>
        /// <returns>An instance of an List{T} that can be used for testing.</returns>
        protected virtual List<T> GenericListFactory() => new List<T>();

        /// <summary>
        /// Creates an instance of an List{T} that can be used for testing.
        /// </summary>
        /// <param name="count">The number of unique items that the returned IList{T} contains.</param>
        /// <returns>An instance of an List{T} that can be used for testing.</returns>
        protected virtual List<T> GenericListFactory(int count)
        {
            List<T> collection = GenericListFactory();
            AddToCollection(collection, count);
            return collection;
        }

        protected virtual void AddToCollection(ICollection<T> collection, int numberOfItemsToAdd)
        {
            int seed = 9600;
            IEqualityComparer<T> comparer = GetIEqualityComparer();
            while (collection.Count < numberOfItemsToAdd)
            {
                T toAdd = CreateT(seed++);
                while (collection.Contains(toAdd, comparer) || InvalidValues.Contains(toAdd, comparer))
                    toAdd = CreateT(seed++);
                collection.Add(toAdd);
            }
        }

        // Similar to the CreateList() method from: https://github.com/dotnet/dotnet/blob/eb7e6f101f8088e6d4f816c73c0ce7bec94d1e17/src/runtime/src/libraries/Common/tests/System/Collections/TestBase.Generic.cs#L173
        internal void WriteData(
            ref ValueListBuilder<T> list,
            int count,
            IEnumerable<T>? enumerableToMatchTo = null,
            int numberOfMatchingElements = 0,
            int numberOfDuplicateElements = 0)
        {
            int seed = 528;
            int duplicateAdded = 0;
            List<T>? match = null;

            // Add matching elements.
            if (enumerableToMatchTo is not null)
            {
                match = new List<T>(enumerableToMatchTo);
                for (int i = 0; i < numberOfMatchingElements; i++)
                {
                    list.Append(match[i]);
                    while (duplicateAdded++ < numberOfDuplicateElements)
                        list.Append(match[i]);
                }
            }

            // Add elements to reach the desired count.
            while (list.Length < count)
            {
                T toAdd = CreateT(seed++);
                while (list.AsSpan().Contains(toAdd) || (match is not null && match.Contains(toAdd)))
                    toAdd = CreateT(seed++);
                list.Append(toAdd);
                while (duplicateAdded++ < numberOfDuplicateElements)
                    list.Append(toAdd);
            }

            // Validate that the Enumerable fits the guidelines as expected
            Debug.Assert(list.Length == count);
            if (match is not null)
            {
                int actualMatchingCount = 0;
                foreach (T lookingFor in match)
                    actualMatchingCount += list.AsSpan().Contains(lookingFor) ? 1 : 0;
                Assert.Equal(numberOfMatchingElements, actualMatchingCount);
            }
        }
    }
}
