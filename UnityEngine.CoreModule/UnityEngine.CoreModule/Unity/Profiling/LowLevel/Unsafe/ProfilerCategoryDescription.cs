using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000029 RID: 41
	[StructLayout(2, Size = 24)]
	public readonly struct ProfilerCategoryDescription
	{
		// Token: 0x0400006F RID: 111
		[FieldOffset(0)]
		public readonly ushort Id;

		// Token: 0x04000070 RID: 112
		[FieldOffset(2)]
		public readonly ushort Flags;

		// Token: 0x04000071 RID: 113
		[FieldOffset(4)]
		public readonly Color32 Color;

		// Token: 0x04000072 RID: 114
		[FieldOffset(8)]
		private readonly int reserved0;

		// Token: 0x04000073 RID: 115
		[FieldOffset(12)]
		public readonly int NameUtf8Len;

		// Token: 0x04000074 RID: 116
		[FieldOffset(16)]
		public unsafe readonly byte* NameUtf8;
	}
}
