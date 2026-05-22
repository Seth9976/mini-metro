using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x02000750 RID: 1872
	[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(QueueDebugView<>))]
	[Serializable]
	public class Queue<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		// Token: 0x06003C9C RID: 15516 RVA: 0x000E76E9 File Offset: 0x000E58E9
		public Queue()
		{
			this._array = Array.Empty<T>();
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x000E76FC File Offset: 0x000E58FC
		public Queue(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity", capacity, "Non-negative number required.");
			}
			this._array = new T[capacity];
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06003C9E RID: 15518 RVA: 0x000E772A File Offset: 0x000E592A
		public int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x000E7732 File Offset: 0x000E5932
		object ICollection.SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x000E7754 File Offset: 0x000E5954
		public void Clear()
		{
			if (this._size != 0)
			{
				if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
				{
					if (this._head < this._tail)
					{
						Array.Clear(this._array, this._head, this._size);
					}
					else
					{
						Array.Clear(this._array, this._head, this._array.Length - this._head);
						Array.Clear(this._array, 0, this._tail);
					}
				}
				this._size = 0;
			}
			this._head = 0;
			this._tail = 0;
			this._version++;
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x000E77EC File Offset: 0x000E59EC
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException("Only single dimensional arrays are supported for the requested action.", "array");
			}
			if (array.GetLowerBound(0) != 0)
			{
				throw new ArgumentException("The lower bound of target array must be zero.", "array");
			}
			int length = array.Length;
			if (index < 0 || index > length)
			{
				throw new ArgumentOutOfRangeException("index", index, "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if (length - index < this._size)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			int num = this._size;
			if (num == 0)
			{
				return;
			}
			try
			{
				int num2 = ((this._array.Length - this._head < num) ? (this._array.Length - this._head) : num);
				Array.Copy(this._array, this._head, array, index, num2);
				num -= num2;
				if (num > 0)
				{
					Array.Copy(this._array, 0, array, index + this._array.Length - this._head, num);
				}
			}
			catch (ArrayTypeMismatchException)
			{
				throw new ArgumentException("Target array type is not compatible with the type of items in the collection.", "array");
			}
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x000E7904 File Offset: 0x000E5B04
		public void Enqueue(T item)
		{
			if (this._size == this._array.Length)
			{
				int num = (int)((long)this._array.Length * 200L / 100L);
				if (num < this._array.Length + 4)
				{
					num = this._array.Length + 4;
				}
				this.SetCapacity(num);
			}
			this._array[this._tail] = item;
			this.MoveNext(ref this._tail);
			this._size++;
			this._version++;
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x000E7990 File Offset: 0x000E5B90
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new Queue<T>.Enumerator(this);
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x000E7990 File Offset: 0x000E5B90
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Queue<T>.Enumerator(this);
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x000E79A0 File Offset: 0x000E5BA0
		public T Dequeue()
		{
			int head = this._head;
			T[] array = this._array;
			if (this._size == 0)
			{
				this.ThrowForEmptyQueue();
			}
			T t = array[head];
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				array[head] = default(T);
			}
			this.MoveNext(ref this._head);
			this._size--;
			this._version++;
			return t;
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x000E7A10 File Offset: 0x000E5C10
		public T[] ToArray()
		{
			if (this._size == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = new T[this._size];
			if (this._head < this._tail)
			{
				Array.Copy(this._array, this._head, array, 0, this._size);
			}
			else
			{
				Array.Copy(this._array, this._head, array, 0, this._array.Length - this._head);
				Array.Copy(this._array, 0, array, this._array.Length - this._head, this._tail);
			}
			return array;
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x000E7AA8 File Offset: 0x000E5CA8
		private void SetCapacity(int capacity)
		{
			T[] array = new T[capacity];
			if (this._size > 0)
			{
				if (this._head < this._tail)
				{
					Array.Copy(this._array, this._head, array, 0, this._size);
				}
				else
				{
					Array.Copy(this._array, this._head, array, 0, this._array.Length - this._head);
					Array.Copy(this._array, 0, array, this._array.Length - this._head, this._tail);
				}
			}
			this._array = array;
			this._head = 0;
			this._tail = ((this._size == capacity) ? 0 : this._size);
			this._version++;
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x000E7B68 File Offset: 0x000E5D68
		private void MoveNext(ref int index)
		{
			int num = index + 1;
			if (num == this._array.Length)
			{
				num = 0;
			}
			index = num;
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x000E7B8A File Offset: 0x000E5D8A
		private void ThrowForEmptyQueue()
		{
			throw new InvalidOperationException("Queue empty.");
		}

		// Token: 0x04002050 RID: 8272
		private T[] _array;

		// Token: 0x04002051 RID: 8273
		private int _head;

		// Token: 0x04002052 RID: 8274
		private int _tail;

		// Token: 0x04002053 RID: 8275
		private int _size;

		// Token: 0x04002054 RID: 8276
		private int _version;

		// Token: 0x04002055 RID: 8277
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002056 RID: 8278
		private const int MinimumGrow = 4;

		// Token: 0x04002057 RID: 8279
		private const int GrowFactor = 200;

		// Token: 0x02000751 RID: 1873
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06003CAB RID: 15531 RVA: 0x000E7B96 File Offset: 0x000E5D96
			internal Enumerator(Queue<T> q)
			{
				this._q = q;
				this._version = q._version;
				this._index = -1;
				this._currentElement = default(T);
			}

			// Token: 0x06003CAC RID: 15532 RVA: 0x000E7BBE File Offset: 0x000E5DBE
			public void Dispose()
			{
				this._index = -2;
				this._currentElement = default(T);
			}

			// Token: 0x06003CAD RID: 15533 RVA: 0x000E7BD4 File Offset: 0x000E5DD4
			public bool MoveNext()
			{
				if (this._version != this._q._version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				if (this._index == -2)
				{
					return false;
				}
				this._index++;
				if (this._index == this._q._size)
				{
					this._index = -2;
					this._currentElement = default(T);
					return false;
				}
				T[] array = this._q._array;
				int num = array.Length;
				int num2 = this._q._head + this._index;
				if (num2 >= num)
				{
					num2 -= num;
				}
				this._currentElement = array[num2];
				return true;
			}

			// Token: 0x17000A17 RID: 2583
			// (get) Token: 0x06003CAE RID: 15534 RVA: 0x000E7C7B File Offset: 0x000E5E7B
			public T Current
			{
				get
				{
					if (this._index < 0)
					{
						this.ThrowEnumerationNotStartedOrEnded();
					}
					return this._currentElement;
				}
			}

			// Token: 0x06003CAF RID: 15535 RVA: 0x000E7C92 File Offset: 0x000E5E92
			private void ThrowEnumerationNotStartedOrEnded()
			{
				throw new InvalidOperationException((this._index == -1) ? "Enumeration has not started. Call MoveNext." : "Enumeration already finished.");
			}

			// Token: 0x17000A18 RID: 2584
			// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x000E7CAE File Offset: 0x000E5EAE
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06003CB1 RID: 15537 RVA: 0x000E7CBB File Offset: 0x000E5EBB
			void IEnumerator.Reset()
			{
				if (this._version != this._q._version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this._index = -1;
				this._currentElement = default(T);
			}

			// Token: 0x04002058 RID: 8280
			private readonly Queue<T> _q;

			// Token: 0x04002059 RID: 8281
			private readonly int _version;

			// Token: 0x0400205A RID: 8282
			private int _index;

			// Token: 0x0400205B RID: 8283
			private T _currentElement;
		}
	}
}
