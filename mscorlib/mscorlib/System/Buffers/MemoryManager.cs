using System;

namespace System.Buffers
{
	// Token: 0x02000770 RID: 1904
	public abstract class MemoryManager<T>
	{
		// Token: 0x06003D64 RID: 15716
		public abstract Span<T> GetSpan();

		// Token: 0x06003D65 RID: 15717
		public abstract MemoryHandle Pin(int elementIndex = 0);

		// Token: 0x06003D66 RID: 15718 RVA: 0x000E9DC7 File Offset: 0x000E7FC7
		protected internal virtual bool TryGetArray(out ArraySegment<T> segment)
		{
			segment = default(ArraySegment<T>);
			return false;
		}
	}
}
