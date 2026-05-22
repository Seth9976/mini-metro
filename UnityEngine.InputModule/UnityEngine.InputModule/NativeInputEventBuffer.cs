using System;
using System.Runtime.InteropServices;

namespace UnityEngineInternal.Input
{
	// Token: 0x02000003 RID: 3
	[StructLayout(2, Pack = 1, Size = 20)]
	internal struct NativeInputEventBuffer
	{
		// Token: 0x04000001 RID: 1
		[FieldOffset(0)]
		public unsafe void* eventBuffer;

		// Token: 0x04000002 RID: 2
		[FieldOffset(8)]
		public int eventCount;

		// Token: 0x04000003 RID: 3
		[FieldOffset(12)]
		public int sizeInBytes;

		// Token: 0x04000004 RID: 4
		[FieldOffset(16)]
		public int capacityInBytes;
	}
}
