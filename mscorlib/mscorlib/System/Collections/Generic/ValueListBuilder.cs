using System;
using System.Buffers;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000747 RID: 1863
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[DefaultMember("Item")]
	internal ref struct ValueListBuilder<T>
	{
		// Token: 0x06003C73 RID: 15475 RVA: 0x000E6EE3 File Offset: 0x000E50E3
		public ValueListBuilder(Span<T> initialSpan)
		{
			this._span = initialSpan;
			this._arrayFromPool = null;
			this._pos = 0;
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x000E6EFA File Offset: 0x000E50FA
		public int Length
		{
			get
			{
				return this._pos;
			}
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x000E6F04 File Offset: 0x000E5104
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

		// Token: 0x06003C76 RID: 15478 RVA: 0x000E6F47 File Offset: 0x000E5147
		public ReadOnlySpan<T> AsSpan()
		{
			return this._span.Slice(0, this._pos);
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x000E6F60 File Offset: 0x000E5160
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			if (this._arrayFromPool != null)
			{
				ArrayPool<T>.Shared.Return(this._arrayFromPool, false);
				this._arrayFromPool = null;
			}
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x000E6F84 File Offset: 0x000E5184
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

		// Token: 0x0400203D RID: 8253
		private Span<T> _span;

		// Token: 0x0400203E RID: 8254
		private T[] _arrayFromPool;

		// Token: 0x0400203F RID: 8255
		private int _pos;
	}
}
