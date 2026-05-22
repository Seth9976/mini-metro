using System;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Collections
{
	// Token: 0x02000044 RID: 68
	[NativeContainer]
	internal struct NativeArrayDispose
	{
		// Token: 0x0600008D RID: 141 RVA: 0x00002F54 File Offset: 0x00001154
		public void Dispose()
		{
			UnsafeUtility.FreeTracked(this.m_Buffer, this.m_AllocatorLabel);
		}

		// Token: 0x040000C6 RID: 198
		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		// Token: 0x040000C7 RID: 199
		internal Allocator m_AllocatorLabel;
	}
}
