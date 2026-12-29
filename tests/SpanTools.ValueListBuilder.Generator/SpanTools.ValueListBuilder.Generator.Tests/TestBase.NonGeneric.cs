// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;

namespace SpanTools.Generator.Tests
{
    public abstract class TestBase
    {
        #region Helper Methods

        public static IEnumerable<object[]> ValidCollectionSizes()
        {
            yield return new object[] { 0 };
            yield return new object[] { 1 };
            yield return new object[] { 75 };
        }

        public enum EnumerableType
        {
            HashSet,
#if FEATURE_J2N_2_0_OR_GREATER
            JCGHashSet,
#endif
            List,
#if FEATURE_J2N_2_0_OR_GREATER
            JCGList,
#endif
            Queue,
            Lazy,
        };

        #endregion Helper Methods
    }
}
