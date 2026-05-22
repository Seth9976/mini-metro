using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200001A RID: 26
	internal readonly struct Buffer<TElement>
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00006A7C File Offset: 0x00004C7C
		internal Buffer(IEnumerable<TElement> source)
		{
			IIListProvider<TElement> iilistProvider = source as IIListProvider<TElement>;
			if (iilistProvider != null)
			{
				TElement[] array = iilistProvider.ToArray();
				this._items = array;
				this._count = array.Length;
				return;
			}
			this._items = global::System.Collections.Generic.EnumerableHelpers.ToArray<TElement>(source, out this._count);
		}

		// Token: 0x04000041 RID: 65
		internal readonly TElement[] _items;

		// Token: 0x04000042 RID: 66
		internal readonly int _count;
	}
}
