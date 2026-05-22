using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200001E RID: 30
	internal sealed class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement>
	{
		// Token: 0x060000FF RID: 255 RVA: 0x00006F30 File Offset: 0x00005130
		internal OrderedEnumerable(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, OrderedEnumerable<TElement> parent)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			this._source = source;
			this._parent = parent;
			if (keySelector == null)
			{
				throw Error.ArgumentNull("keySelector");
			}
			this._keySelector = keySelector;
			this._comparer = comparer ?? Comparer<TKey>.Default;
			this._descending = descending;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006F90 File Offset: 0x00005190
		internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next)
		{
			EnumerableSorter<TElement> enumerableSorter = new EnumerableSorter<TElement, TKey>(this._keySelector, this._comparer, this._descending, next);
			if (this._parent != null)
			{
				enumerableSorter = this._parent.GetEnumerableSorter(enumerableSorter);
			}
			return enumerableSorter;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006FCC File Offset: 0x000051CC
		internal override CachingComparer<TElement> GetComparer(CachingComparer<TElement> childComparer)
		{
			CachingComparer<TElement> cachingComparer = ((childComparer == null) ? new CachingComparer<TElement, TKey>(this._keySelector, this._comparer, this._descending) : new CachingComparerWithChild<TElement, TKey>(this._keySelector, this._comparer, this._descending, childComparer));
			if (this._parent == null)
			{
				return cachingComparer;
			}
			return this._parent.GetComparer(cachingComparer);
		}

		// Token: 0x0400004A RID: 74
		private readonly OrderedEnumerable<TElement> _parent;

		// Token: 0x0400004B RID: 75
		private readonly Func<TElement, TKey> _keySelector;

		// Token: 0x0400004C RID: 76
		private readonly IComparer<TKey> _comparer;

		// Token: 0x0400004D RID: 77
		private readonly bool _descending;
	}
}
