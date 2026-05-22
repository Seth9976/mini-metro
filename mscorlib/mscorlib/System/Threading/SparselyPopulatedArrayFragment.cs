using System;

namespace System.Threading
{
	// Token: 0x0200022C RID: 556
	internal class SparselyPopulatedArrayFragment<T> where T : class
	{
		// Token: 0x06001440 RID: 5184 RVA: 0x00051DAA File Offset: 0x0004FFAA
		internal SparselyPopulatedArrayFragment(int size)
			: this(size, null)
		{
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00051DB4 File Offset: 0x0004FFB4
		internal SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
		{
			this._elements = new T[size];
			this._freeCount = size;
			this._prev = prev;
		}

		// Token: 0x1700021E RID: 542
		internal T this[int index]
		{
			get
			{
				return Volatile.Read<T>(ref this._elements[index]);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x00051DED File Offset: 0x0004FFED
		internal int Length
		{
			get
			{
				return this._elements.Length;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x00051DF7 File Offset: 0x0004FFF7
		internal SparselyPopulatedArrayFragment<T> Prev
		{
			get
			{
				return this._prev;
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00051E04 File Offset: 0x00050004
		internal T SafeAtomicRemove(int index, T expectedElement)
		{
			T t = Interlocked.CompareExchange<T>(ref this._elements[index], default(T), expectedElement);
			if (t != null)
			{
				this._freeCount++;
			}
			return t;
		}

		// Token: 0x04000A71 RID: 2673
		internal readonly T[] _elements;

		// Token: 0x04000A72 RID: 2674
		internal volatile int _freeCount;

		// Token: 0x04000A73 RID: 2675
		internal volatile SparselyPopulatedArrayFragment<T> _next;

		// Token: 0x04000A74 RID: 2676
		internal volatile SparselyPopulatedArrayFragment<T> _prev;
	}
}
