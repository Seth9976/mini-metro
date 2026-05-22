using System;
using System.Collections;
using System.Collections.Generic;

namespace Unity.Cloud
{
	// Token: 0x02000348 RID: 840
	public class CyclicalList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x060022F9 RID: 8953 RVA: 0x000DE2CA File Offset: 0x000DC4CA
		public CyclicalList(int capacity)
		{
			this.items = new T[capacity];
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000DE2DE File Offset: 0x000DC4DE
		public int Capacity
		{
			get
			{
				return this.items.Length;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060022FB RID: 8955 RVA: 0x000DE2E8 File Offset: 0x000DC4E8
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x00003D18 File Offset: 0x00001F18
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008CB RID: 2251
		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= this.count)
				{
					throw new IndexOutOfRangeException();
				}
				return this.items[this.GetPointer(index)];
			}
			set
			{
				if (index < 0 || index >= this.count)
				{
					throw new IndexOutOfRangeException();
				}
				this.items[this.GetPointer(index)] = value;
			}
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000DE340 File Offset: 0x000DC540
		public void Add(T item)
		{
			this.items[this.nextPointer] = item;
			this.count++;
			if (this.count > this.items.Length)
			{
				this.count = this.items.Length;
			}
			this.nextPointer++;
			if (this.nextPointer >= this.items.Length)
			{
				this.nextPointer = 0;
			}
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000DE3B0 File Offset: 0x000DC5B0
		public void Clear()
		{
			this.count = 0;
			this.nextPointer = 0;
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000DE3C0 File Offset: 0x000DC5C0
		public bool Contains(T item)
		{
			foreach (T t in this)
			{
				if (t.Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000DE420 File Offset: 0x000DC620
		public void CopyTo(T[] array, int arrayIndex)
		{
			int num = 0;
			foreach (T t in this)
			{
				int num2 = arrayIndex + num;
				if (num2 >= array.Length)
				{
					break;
				}
				array[num2] = t;
				num++;
			}
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000DE47C File Offset: 0x000DC67C
		public IEnumerator<T> GetEnumerator()
		{
			return new CyclicalList<T>.Enumerator(this);
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000DE489 File Offset: 0x000DC689
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000DE491 File Offset: 0x000DC691
		public T GetNextEviction()
		{
			return this.items[this.nextPointer];
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000DE4A4 File Offset: 0x000DC6A4
		private int GetPointer(int index)
		{
			if (index < 0 || index >= this.count)
			{
				throw new IndexOutOfRangeException();
			}
			if (this.count < this.items.Length)
			{
				return index;
			}
			return (this.nextPointer + index) % this.count;
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000DE4DC File Offset: 0x000DC6DC
		public int IndexOf(T item)
		{
			int num = 0;
			foreach (T t in this)
			{
				if (t.Equals(item))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000DE540 File Offset: 0x000DC740
		public void Insert(int index, T item)
		{
			if (index < 0 || index >= this.count)
			{
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00003D18 File Offset: 0x00001F18
		public bool Remove(T item)
		{
			return false;
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000DE540 File Offset: 0x000DC740
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.count)
			{
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x040017F4 RID: 6132
		private int count;

		// Token: 0x040017F5 RID: 6133
		private T[] items;

		// Token: 0x040017F6 RID: 6134
		private int nextPointer;

		// Token: 0x02000349 RID: 841
		private struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x0600230B RID: 8971 RVA: 0x000DE555 File Offset: 0x000DC755
			public Enumerator(CyclicalList<T> list)
			{
				this.list = list;
				this.currentIndex = -1;
			}

			// Token: 0x170008CC RID: 2252
			// (get) Token: 0x0600230C RID: 8972 RVA: 0x000DE568 File Offset: 0x000DC768
			public T Current
			{
				get
				{
					if (this.currentIndex < 0 || this.currentIndex >= this.list.Count)
					{
						return default(T);
					}
					return this.list[this.currentIndex];
				}
			}

			// Token: 0x170008CD RID: 2253
			// (get) Token: 0x0600230D RID: 8973 RVA: 0x000DE5AC File Offset: 0x000DC7AC
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600230E RID: 8974 RVA: 0x00004B87 File Offset: 0x00002D87
			public void Dispose()
			{
			}

			// Token: 0x0600230F RID: 8975 RVA: 0x000DE5B9 File Offset: 0x000DC7B9
			public bool MoveNext()
			{
				this.currentIndex++;
				return this.currentIndex < this.list.count;
			}

			// Token: 0x06002310 RID: 8976 RVA: 0x000DE5DC File Offset: 0x000DC7DC
			public void Reset()
			{
				this.currentIndex = 0;
			}

			// Token: 0x040017F7 RID: 6135
			private int currentIndex;

			// Token: 0x040017F8 RID: 6136
			private CyclicalList<T> list;
		}
	}
}
