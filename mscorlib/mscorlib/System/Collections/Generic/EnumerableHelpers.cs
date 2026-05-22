using System;

namespace System.Collections.Generic
{
	// Token: 0x02000749 RID: 1865
	internal static class EnumerableHelpers
	{
		// Token: 0x06003C7F RID: 15487 RVA: 0x000E70C8 File Offset: 0x000E52C8
		internal static T[] ToArray<T>(IEnumerable<T> source)
		{
			ICollection<T> collection = source as ICollection<T>;
			if (collection == null)
			{
				LargeArrayBuilder<T> largeArrayBuilder = new LargeArrayBuilder<T>(true);
				largeArrayBuilder.AddRange(source);
				return largeArrayBuilder.ToArray();
			}
			int count = collection.Count;
			if (count == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[count];
			collection.CopyTo(array, 0);
			return array;
		}
	}
}
