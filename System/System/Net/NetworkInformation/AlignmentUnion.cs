using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200057C RID: 1404
	[StructLayout(2)]
	internal struct AlignmentUnion
	{
		// Token: 0x04001833 RID: 6195
		[FieldOffset(0)]
		public ulong Alignment;

		// Token: 0x04001834 RID: 6196
		[FieldOffset(0)]
		public int Length;

		// Token: 0x04001835 RID: 6197
		[FieldOffset(4)]
		public int IfIndex;
	}
}
