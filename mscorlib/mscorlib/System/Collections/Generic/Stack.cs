using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x02000753 RID: 1875
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(StackDebugView<>))]
	[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class Stack<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		// Token: 0x06003CB2 RID: 15538 RVA: 0x000E7CEE File Offset: 0x000E5EEE
		public Stack()
		{
			this._array = Array.Empty<T>();
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x000E7D01 File Offset: 0x000E5F01
		public Stack(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity", capacity, "Non-negative number required.");
			}
			this._array = new T[capacity];
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003CB4 RID: 15540 RVA: 0x000E7D2F File Offset: 0x000E5F2F
		public int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x000E7D37 File Offset: 0x000E5F37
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

		// Token: 0x06003CB7 RID: 15543 RVA: 0x000E7D59 File Offset: 0x000E5F59
		public void Clear()
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				Array.Clear(this._array, 0, this._size);
			}
			this._size = 0;
			this._version++;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x000E7D89 File Offset: 0x000E5F89
		public bool Contains(T item)
		{
			return this._size != 0 && Array.LastIndexOf<T>(this._array, item, this._size - 1) != -1;
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x000E7DB0 File Offset: 0x000E5FB0
		void ICollection.CopyTo(Array array, int arrayIndex)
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
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if (array.Length - arrayIndex < this._size)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			try
			{
				Array.Copy(this._array, 0, array, arrayIndex, this._size);
				Array.Reverse(array, arrayIndex, this._size);
			}
			catch (ArrayTypeMismatchException)
			{
				throw new ArgumentException("Target array type is not compatible with the type of items in the collection.", "array");
			}
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x000E7E80 File Offset: 0x000E6080
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new Stack<T>.Enumerator(this);
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x000E7E80 File Offset: 0x000E6080
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Stack<T>.Enumerator(this);
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x000E7E90 File Offset: 0x000E6090
		public T Peek()
		{
			int num = this._size - 1;
			T[] array = this._array;
			if (num >= array.Length)
			{
				this.ThrowForEmptyStack();
			}
			return array[num];
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x000E7EC0 File Offset: 0x000E60C0
		public T Pop()
		{
			int num = this._size - 1;
			T[] array = this._array;
			if (num >= array.Length)
			{
				this.ThrowForEmptyStack();
			}
			this._version++;
			this._size = num;
			T t = array[num];
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				array[num] = default(T);
			}
			return t;
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x000E7F1C File Offset: 0x000E611C
		public void Push(T item)
		{
			int size = this._size;
			T[] array = this._array;
			if (size < array.Length)
			{
				array[size] = item;
				this._version++;
				this._size = size + 1;
				return;
			}
			this.PushWithResize(item);
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x000E7F64 File Offset: 0x000E6164
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void PushWithResize(T item)
		{
			Array.Resize<T>(ref this._array, (this._array.Length == 0) ? 4 : (2 * this._array.Length));
			this._array[this._size] = item;
			this._version++;
			this._size++;
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x000E7FC0 File Offset: 0x000E61C0
		private void ThrowForEmptyStack()
		{
			throw new InvalidOperationException("Stack empty.");
		}

		// Token: 0x0400205C RID: 8284
		private T[] _array;

		// Token: 0x0400205D RID: 8285
		private int _size;

		// Token: 0x0400205E RID: 8286
		private int _version;

		// Token: 0x0400205F RID: 8287
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002060 RID: 8288
		private const int DefaultCapacity = 4;

		// Token: 0x02000754 RID: 1876
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06003CC1 RID: 15553 RVA: 0x000E7FCC File Offset: 0x000E61CC
			internal Enumerator(Stack<T> stack)
			{
				this._stack = stack;
				this._version = stack._version;
				this._index = -2;
				this._currentElement = default(T);
			}

			// Token: 0x06003CC2 RID: 15554 RVA: 0x000E7FF5 File Offset: 0x000E61F5
			public void Dispose()
			{
				this._index = -1;
			}

			// Token: 0x06003CC3 RID: 15555 RVA: 0x000E8000 File Offset: 0x000E6200
			public bool MoveNext()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				if (this._index == -2)
				{
					this._index = this._stack._size - 1;
					bool flag = this._index >= 0;
					if (flag)
					{
						this._currentElement = this._stack._array[this._index];
					}
					return flag;
				}
				if (this._index == -1)
				{
					return false;
				}
				int num = this._index - 1;
				this._index = num;
				bool flag2 = num >= 0;
				if (flag2)
				{
					this._currentElement = this._stack._array[this._index];
					return flag2;
				}
				this._currentElement = default(T);
				return flag2;
			}

			// Token: 0x17000A1C RID: 2588
			// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x000E80C2 File Offset: 0x000E62C2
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

			// Token: 0x06003CC5 RID: 15557 RVA: 0x000E80D9 File Offset: 0x000E62D9
			private void ThrowEnumerationNotStartedOrEnded()
			{
				throw new InvalidOperationException((this._index == -2) ? "Enumeration has not started. Call MoveNext." : "Enumeration already finished.");
			}

			// Token: 0x17000A1D RID: 2589
			// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x000E80F6 File Offset: 0x000E62F6
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06003CC7 RID: 15559 RVA: 0x000E8103 File Offset: 0x000E6303
			void IEnumerator.Reset()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this._index = -2;
				this._currentElement = default(T);
			}

			// Token: 0x04002061 RID: 8289
			private readonly Stack<T> _stack;

			// Token: 0x04002062 RID: 8290
			private readonly int _version;

			// Token: 0x04002063 RID: 8291
			private int _index;

			// Token: 0x04002064 RID: 8292
			private T _currentElement;
		}
	}
}
