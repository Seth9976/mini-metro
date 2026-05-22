using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000021 RID: 33
	internal sealed class CachingComparerWithChild<TElement, TKey> : CachingComparer<TElement, TKey>
	{
		// Token: 0x06000108 RID: 264 RVA: 0x000070B0 File Offset: 0x000052B0
		public CachingComparerWithChild(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, CachingComparer<TElement> child)
			: base(keySelector, comparer, descending)
		{
			this._child = child;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000070C4 File Offset: 0x000052C4
		internal override int Compare(TElement element, bool cacheLower)
		{
			TKey tkey = this._keySelector(element);
			int num = (this._descending ? this._comparer.Compare(this._lastKey, tkey) : this._comparer.Compare(tkey, this._lastKey));
			if (num == 0)
			{
				return this._child.Compare(element, cacheLower);
			}
			if (cacheLower == num < 0)
			{
				this._lastKey = tkey;
				this._child.SetElement(element);
			}
			return num;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007139 File Offset: 0x00005339
		internal override void SetElement(TElement element)
		{
			base.SetElement(element);
			this._child.SetElement(element);
		}

		// Token: 0x04000052 RID: 82
		private readonly CachingComparer<TElement> _child;
	}
}
