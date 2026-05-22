using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000380 RID: 896
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	internal ref struct ValueListBuilder<T>
	{
		// Token: 0x06001707 RID: 5895 RVA: 0x0005E0B5 File Offset: 0x0005C2B5
		public ValueListBuilder(Span<T> initialSpan)
		{
			this._span = initialSpan;
			this._arrayFromPool = null;
			this._pos = 0;
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x0005E0CC File Offset: 0x0005C2CC
		public int Length
		{
			get
			{
				return this._pos;
			}
		}

		// Token: 0x170004FD RID: 1277
		public ref T this[int index]
		{
			get
			{
				return this._span[index];
			}
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0005E0E4 File Offset: 0x0005C2E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Append(T item)
		{
			int pos = this._pos;
			if (pos >= this._span.Length)
			{
				this.Grow();
			}
			*this._span[pos] = item;
			this._pos = pos + 1;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0005E127 File Offset: 0x0005C327
		public ReadOnlySpan<T> AsSpan()
		{
			return this._span.Slice(0, this._pos);
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0005E140 File Offset: 0x0005C340
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			if (this._arrayFromPool != null)
			{
				ArrayPool<T>.Shared.Return(this._arrayFromPool, false);
				this._arrayFromPool = null;
			}
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0005E164 File Offset: 0x0005C364
		private void Grow()
		{
			T[] array = ArrayPool<T>.Shared.Rent(this._span.Length * 2);
			this._span.TryCopyTo(array);
			T[] arrayFromPool = this._arrayFromPool;
			this._span = (this._arrayFromPool = array);
			if (arrayFromPool != null)
			{
				ArrayPool<T>.Shared.Return(arrayFromPool, false);
			}
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0005E1C6 File Offset: 0x0005C3C6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe T Pop()
		{
			this._pos--;
			return *this._span[this._pos];
		}

		// Token: 0x04000CED RID: 3309
		private Span<T> _span;

		// Token: 0x04000CEE RID: 3310
		private T[] _arrayFromPool;

		// Token: 0x04000CEF RID: 3311
		private int _pos;
	}
}
