using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000023 RID: 35
	internal sealed class EnumerableSorter<TElement, TKey> : EnumerableSorter<TElement>
	{
		// Token: 0x06000113 RID: 275 RVA: 0x000071BC File Offset: 0x000053BC
		internal EnumerableSorter(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next)
		{
			this._keySelector = keySelector;
			this._comparer = comparer;
			this._descending = descending;
			this._next = next;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000071E4 File Offset: 0x000053E4
		internal override void ComputeKeys(TElement[] elements, int count)
		{
			this._keys = new TKey[count];
			for (int i = 0; i < count; i++)
			{
				this._keys[i] = this._keySelector(elements[i]);
			}
			EnumerableSorter<TElement> next = this._next;
			if (next == null)
			{
				return;
			}
			next.ComputeKeys(elements, count);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000723C File Offset: 0x0000543C
		internal override int CompareAnyKeys(int index1, int index2)
		{
			int num = this._comparer.Compare(this._keys[index1], this._keys[index2]);
			if (num == 0)
			{
				if (this._next == null)
				{
					return index1 - index2;
				}
				return this._next.CompareAnyKeys(index1, index2);
			}
			else
			{
				if (this._descending == num > 0)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007299 File Offset: 0x00005499
		private int CompareKeys(int index1, int index2)
		{
			if (index1 != index2)
			{
				return this.CompareAnyKeys(index1, index2);
			}
			return 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000072A9 File Offset: 0x000054A9
		protected override void QuickSort(int[] keys, int lo, int hi)
		{
			Array.Sort<int>(keys, lo, hi - lo + 1, Comparer<int>.Create(new Comparison<int>(this.CompareAnyKeys)));
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000072CC File Offset: 0x000054CC
		protected override int QuickSelect(int[] map, int right, int idx)
		{
			int num = 0;
			do
			{
				int num2 = num;
				int num3 = right;
				int num4 = map[num2 + (num3 - num2 >> 1)];
				do
				{
					if (num2 < map.Length)
					{
						if (this.CompareKeys(num4, map[num2]) > 0)
						{
							num2++;
							continue;
						}
					}
					while (num3 >= 0 && this.CompareKeys(num4, map[num3]) < 0)
					{
						num3--;
					}
					if (num2 > num3)
					{
						break;
					}
					if (num2 < num3)
					{
						int num5 = map[num2];
						map[num2] = map[num3];
						map[num3] = num5;
					}
					num2++;
					num3--;
				}
				while (num2 <= num3);
				if (num2 <= idx)
				{
					num = num2 + 1;
				}
				else
				{
					right = num3 - 1;
				}
				if (num3 - num <= right - num2)
				{
					if (num < num3)
					{
						right = num3;
					}
					num = num2;
				}
				else
				{
					if (num2 < right)
					{
						num = num2;
					}
					right = num3;
				}
			}
			while (num < right);
			return map[idx];
		}

		// Token: 0x04000053 RID: 83
		private readonly Func<TElement, TKey> _keySelector;

		// Token: 0x04000054 RID: 84
		private readonly IComparer<TKey> _comparer;

		// Token: 0x04000055 RID: 85
		private readonly bool _descending;

		// Token: 0x04000056 RID: 86
		private readonly EnumerableSorter<TElement> _next;

		// Token: 0x04000057 RID: 87
		private TKey[] _keys;
	}
}
