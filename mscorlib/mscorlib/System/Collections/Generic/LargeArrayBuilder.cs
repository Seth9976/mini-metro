using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x0200074A RID: 1866
	internal struct LargeArrayBuilder<T>
	{
		// Token: 0x06003C80 RID: 15488 RVA: 0x000E7117 File Offset: 0x000E5317
		public LargeArrayBuilder(bool initialize)
		{
			this = new LargeArrayBuilder<T>(int.MaxValue);
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x000E7124 File Offset: 0x000E5324
		public LargeArrayBuilder(int maxCapacity)
		{
			this = default(LargeArrayBuilder<T>);
			this._first = (this._current = Array.Empty<T>());
			this._maxCapacity = maxCapacity;
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000E7154 File Offset: 0x000E5354
		public void AddRange(IEnumerable<T> items)
		{
			using (IEnumerator<T> enumerator = items.GetEnumerator())
			{
				T[] current = this._current;
				int num = this._index;
				while (enumerator.MoveNext())
				{
					T t = enumerator.Current;
					if (num >= current.Length)
					{
						this.AddWithBufferAllocation(t, ref current, ref num);
					}
					else
					{
						current[num] = t;
					}
					num++;
				}
				this._count += num - this._index;
				this._index = num;
			}
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x000E71E0 File Offset: 0x000E53E0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void AddWithBufferAllocation(T item, ref T[] destination, ref int index)
		{
			this._count += index - this._index;
			this._index = index;
			this.AllocateBuffer();
			destination = this._current;
			index = this._index;
			this._current[index] = item;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x000E7230 File Offset: 0x000E5430
		public void CopyTo(T[] array, int arrayIndex, int count)
		{
			int num = 0;
			while (count > 0)
			{
				T[] buffer = this.GetBuffer(num);
				int num2 = Math.Min(count, buffer.Length);
				Array.Copy(buffer, 0, array, arrayIndex, num2);
				count -= num2;
				arrayIndex += num2;
				num++;
			}
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x000E726F File Offset: 0x000E546F
		public T[] GetBuffer(int index)
		{
			if (index == 0)
			{
				return this._first;
			}
			if (index > this._buffers.Count)
			{
				return this._current;
			}
			return this._buffers[index - 1];
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x000E72A0 File Offset: 0x000E54A0
		public T[] ToArray()
		{
			T[] array;
			if (this.TryMove(out array))
			{
				return array;
			}
			array = new T[this._count];
			this.CopyTo(array, 0, this._count);
			return array;
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x000E72D4 File Offset: 0x000E54D4
		public bool TryMove(out T[] array)
		{
			array = this._first;
			return this._count == this._first.Length;
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x000E72F0 File Offset: 0x000E54F0
		private void AllocateBuffer()
		{
			if (this._count < 8)
			{
				int num = Math.Min((this._count == 0) ? 4 : (this._count * 2), this._maxCapacity);
				this._current = new T[num];
				Array.Copy(this._first, 0, this._current, 0, this._count);
				this._first = this._current;
				return;
			}
			int num2;
			if (this._count == 8)
			{
				num2 = 8;
			}
			else
			{
				this._buffers.Add(this._current);
				num2 = Math.Min(this._count, this._maxCapacity - this._count);
			}
			this._current = new T[num2];
			this._index = 0;
		}

		// Token: 0x04002042 RID: 8258
		private readonly int _maxCapacity;

		// Token: 0x04002043 RID: 8259
		private T[] _first;

		// Token: 0x04002044 RID: 8260
		private ArrayBuilder<T[]> _buffers;

		// Token: 0x04002045 RID: 8261
		private T[] _current;

		// Token: 0x04002046 RID: 8262
		private int _index;

		// Token: 0x04002047 RID: 8263
		private int _count;
	}
}
