using System;

namespace System.Collections.Generic
{
	// Token: 0x02000032 RID: 50
	internal struct ArrayBuilder<T>
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007B85 File Offset: 0x00005D85
		public int Capacity
		{
			get
			{
				T[] array = this._array;
				if (array == null)
				{
					return 0;
				}
				return array.Length;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00007B95 File Offset: 0x00005D95
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700001D RID: 29
		public T this[int index]
		{
			get
			{
				return this._array[index];
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007BAB File Offset: 0x00005DAB
		public void Add(T item)
		{
			if (this._count == this.Capacity)
			{
				this.EnsureCapacity(this._count + 1);
			}
			this.UncheckedAdd(item);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007BD0 File Offset: 0x00005DD0
		public void UncheckedAdd(T item)
		{
			T[] array = this._array;
			int count = this._count;
			this._count = count + 1;
			array[count] = item;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007BFC File Offset: 0x00005DFC
		private void EnsureCapacity(int minimum)
		{
			int capacity = this.Capacity;
			int num = ((capacity == 0) ? 4 : (2 * capacity));
			if (num > 2146435071)
			{
				num = Math.Max(capacity + 1, 2146435071);
			}
			num = Math.Max(num, minimum);
			T[] array = new T[num];
			if (this._count > 0)
			{
				Array.Copy(this._array, 0, array, 0, this._count);
			}
			this._array = array;
		}

		// Token: 0x04000076 RID: 118
		private T[] _array;

		// Token: 0x04000077 RID: 119
		private int _count;
	}
}
