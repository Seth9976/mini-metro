using System;

namespace System.Collections.Generic
{
	// Token: 0x02000748 RID: 1864
	internal struct ArrayBuilder<T>
	{
		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06003C79 RID: 15481 RVA: 0x000E6FE6 File Offset: 0x000E51E6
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

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x000E6FF6 File Offset: 0x000E51F6
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000A12 RID: 2578
		public T this[int index]
		{
			get
			{
				return this._array[index];
			}
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x000E700C File Offset: 0x000E520C
		public void Add(T item)
		{
			if (this._count == this.Capacity)
			{
				this.EnsureCapacity(this._count + 1);
			}
			this.UncheckedAdd(item);
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x000E7034 File Offset: 0x000E5234
		public void UncheckedAdd(T item)
		{
			T[] array = this._array;
			int count = this._count;
			this._count = count + 1;
			array[count] = item;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x000E7060 File Offset: 0x000E5260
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

		// Token: 0x04002040 RID: 8256
		private T[] _array;

		// Token: 0x04002041 RID: 8257
		private int _count;
	}
}
