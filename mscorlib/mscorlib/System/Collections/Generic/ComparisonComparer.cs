using System;

namespace System.Collections.Generic
{
	// Token: 0x02000760 RID: 1888
	[Serializable]
	internal class ComparisonComparer<T> : Comparer<T>
	{
		// Token: 0x06003D17 RID: 15639 RVA: 0x000E92E5 File Offset: 0x000E74E5
		public ComparisonComparer(Comparison<T> comparison)
		{
			this._comparison = comparison;
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x000E92F4 File Offset: 0x000E74F4
		public override int Compare(T x, T y)
		{
			return this._comparison(x, y);
		}

		// Token: 0x04002071 RID: 8305
		private readonly Comparison<T> _comparison;
	}
}
