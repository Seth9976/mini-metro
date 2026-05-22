using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace System.Text
{
	// Token: 0x020002F3 RID: 755
	internal ref struct ValueStringBuilder
	{
		// Token: 0x06001AB5 RID: 6837 RVA: 0x00068D1E File Offset: 0x00066F1E
		public ValueStringBuilder(Span<char> initialBuffer)
		{
			this._arrayToReturnToPool = null;
			this._chars = initialBuffer;
			this._pos = 0;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x00068D35 File Offset: 0x00066F35
		public int Length
		{
			get
			{
				return this._pos;
			}
		}

		// Token: 0x170002DD RID: 733
		public ref char this[int index]
		{
			get
			{
				return this._chars[index];
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00068D4B File Offset: 0x00066F4B
		public override string ToString()
		{
			string text = new string(this._chars.Slice(0, this._pos));
			this.Dispose();
			return text;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00068D70 File Offset: 0x00066F70
		public bool TryCopyTo(Span<char> destination, out int charsWritten)
		{
			if (this._chars.Slice(0, this._pos).TryCopyTo(destination))
			{
				charsWritten = this._pos;
				this.Dispose();
				return true;
			}
			charsWritten = 0;
			this.Dispose();
			return false;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00068DB4 File Offset: 0x00066FB4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Append(char c)
		{
			int pos = this._pos;
			if (pos < this._chars.Length)
			{
				*this._chars[pos] = c;
				this._pos = pos + 1;
				return;
			}
			this.GrowAndAppend(c);
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00068DF8 File Offset: 0x00066FF8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Append(string s)
		{
			int pos = this._pos;
			if (s.Length == 1 && pos < this._chars.Length)
			{
				*this._chars[pos] = s[0];
				this._pos = pos + 1;
				return;
			}
			this.AppendSlow(s);
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00068E48 File Offset: 0x00067048
		private void AppendSlow(string s)
		{
			int pos = this._pos;
			if (pos > this._chars.Length - s.Length)
			{
				this.Grow(s.Length);
			}
			s.AsSpan().CopyTo(this._chars.Slice(pos));
			this._pos += s.Length;
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x00068EAC File Offset: 0x000670AC
		public unsafe void Append(char c, int count)
		{
			if (this._pos > this._chars.Length - count)
			{
				this.Grow(count);
			}
			Span<char> span = this._chars.Slice(this._pos, count);
			for (int i = 0; i < span.Length; i++)
			{
				*span[i] = c;
			}
			this._pos += count;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00068F14 File Offset: 0x00067114
		public unsafe void Append(char* value, int length)
		{
			if (this._pos > this._chars.Length - length)
			{
				this.Grow(length);
			}
			Span<char> span = this._chars.Slice(this._pos, length);
			for (int i = 0; i < span.Length; i++)
			{
				*span[i] = *(value++);
			}
			this._pos += length;
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00068F80 File Offset: 0x00067180
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<char> AppendSpan(int length)
		{
			int pos = this._pos;
			if (pos > this._chars.Length - length)
			{
				this.Grow(length);
			}
			this._pos = pos + length;
			return this._chars.Slice(pos, length);
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00068FC1 File Offset: 0x000671C1
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowAndAppend(char c)
		{
			this.Grow(1);
			this.Append(c);
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x00068FD4 File Offset: 0x000671D4
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow(int requiredAdditionalCapacity)
		{
			char[] array = ArrayPool<char>.Shared.Rent(Math.Max(this._pos + requiredAdditionalCapacity, this._chars.Length * 2));
			this._chars.CopyTo(array);
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this._chars = (this._arrayToReturnToPool = array);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00069044 File Offset: 0x00067244
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this = default(ValueStringBuilder);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x04000CEE RID: 3310
		private char[] _arrayToReturnToPool;

		// Token: 0x04000CEF RID: 3311
		private Span<char> _chars;

		// Token: 0x04000CF0 RID: 3312
		private int _pos;
	}
}
