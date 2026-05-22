using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000020 RID: 32
	internal class CachingComparer<TElement, TKey> : CachingComparer<TElement>
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00007024 File Offset: 0x00005224
		public CachingComparer(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			this._keySelector = keySelector;
			this._comparer = comparer;
			this._descending = descending;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007044 File Offset: 0x00005244
		internal override int Compare(TElement element, bool cacheLower)
		{
			TKey tkey = this._keySelector(element);
			int num = (this._descending ? this._comparer.Compare(this._lastKey, tkey) : this._comparer.Compare(tkey, this._lastKey));
			if (cacheLower == num < 0)
			{
				this._lastKey = tkey;
			}
			return num;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000709C File Offset: 0x0000529C
		internal override void SetElement(TElement element)
		{
			this._lastKey = this._keySelector(element);
		}

		// Token: 0x0400004E RID: 78
		protected readonly Func<TElement, TKey> _keySelector;

		// Token: 0x0400004F RID: 79
		protected readonly IComparer<TKey> _comparer;

		// Token: 0x04000050 RID: 80
		protected readonly bool _descending;

		// Token: 0x04000051 RID: 81
		protected TKey _lastKey;
	}
}
