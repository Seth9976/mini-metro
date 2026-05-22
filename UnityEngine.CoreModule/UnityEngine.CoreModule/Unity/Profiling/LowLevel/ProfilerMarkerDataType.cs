using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x02000026 RID: 38
	public enum ProfilerMarkerDataType : byte
	{
		// Token: 0x0400005D RID: 93
		InstanceId = 1,
		// Token: 0x0400005E RID: 94
		Int32,
		// Token: 0x0400005F RID: 95
		UInt32,
		// Token: 0x04000060 RID: 96
		Int64,
		// Token: 0x04000061 RID: 97
		UInt64,
		// Token: 0x04000062 RID: 98
		Float,
		// Token: 0x04000063 RID: 99
		Double,
		// Token: 0x04000064 RID: 100
		String16 = 9,
		// Token: 0x04000065 RID: 101
		Blob8 = 11,
		// Token: 0x04000066 RID: 102
		GfxResourceId
	}
}
