using System;
using System.Collections.Generic;

namespace System.IO
{
	// Token: 0x020007BD RID: 1981
	internal static class MonoLinqHelper
	{
		// Token: 0x060040B3 RID: 16563 RVA: 0x000F5AD9 File Offset: 0x000F3CD9
		public static T[] ToArray<T>(this IEnumerable<T> source)
		{
			return EnumerableHelpers.ToArray<T>(source);
		}
	}
}
