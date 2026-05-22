using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000027 RID: 39
	[UsedByNativeCode]
	[StructLayout(2, Size = 24)]
	public readonly struct ProfilerRecorderDescription
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000025E3 File Offset: 0x000007E3
		public MarkerFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x04000067 RID: 103
		[FieldOffset(0)]
		private readonly ProfilerCategory category;

		// Token: 0x04000068 RID: 104
		[FieldOffset(2)]
		private readonly MarkerFlags flags;

		// Token: 0x04000069 RID: 105
		[FieldOffset(4)]
		private readonly ProfilerMarkerDataType dataType;

		// Token: 0x0400006A RID: 106
		[FieldOffset(5)]
		private readonly ProfilerMarkerDataUnit unitType;

		// Token: 0x0400006B RID: 107
		[FieldOffset(8)]
		private readonly int reserved0;

		// Token: 0x0400006C RID: 108
		[FieldOffset(12)]
		private readonly int nameUtf8Len;

		// Token: 0x0400006D RID: 109
		[FieldOffset(16)]
		private unsafe readonly byte* nameUtf8;
	}
}
