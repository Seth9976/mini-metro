using System;

namespace System.Linq
{
	// Token: 0x02000022 RID: 34
	internal abstract class EnumerableSorter<TElement>
	{
		// Token: 0x0600010B RID: 267
		internal abstract void ComputeKeys(TElement[] elements, int count);

		// Token: 0x0600010C RID: 268
		internal abstract int CompareAnyKeys(int index1, int index2);

		// Token: 0x0600010D RID: 269 RVA: 0x00007150 File Offset: 0x00005350
		private int[] ComputeMap(TElement[] elements, int count)
		{
			this.ComputeKeys(elements, count);
			int[] array = new int[count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = i;
			}
			return array;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007180 File Offset: 0x00005380
		internal int[] Sort(TElement[] elements, int count)
		{
			int[] array = this.ComputeMap(elements, count);
			this.QuickSort(array, 0, count - 1);
			return array;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000071A2 File Offset: 0x000053A2
		internal TElement ElementAt(TElement[] elements, int count, int idx)
		{
			return elements[this.QuickSelect(this.ComputeMap(elements, count), count - 1, idx)];
		}

		// Token: 0x06000110 RID: 272
		protected abstract void QuickSort(int[] map, int left, int right);

		// Token: 0x06000111 RID: 273
		protected abstract int QuickSelect(int[] map, int right, int idx);
	}
}
