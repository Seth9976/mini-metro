using System;
using UnityEngine.Scripting;

namespace Unity.Collections
{
	// Token: 0x0200003E RID: 62
	[UsedByNativeCode]
	public enum Allocator
	{
		// Token: 0x040000B1 RID: 177
		Invalid,
		// Token: 0x040000B2 RID: 178
		None,
		// Token: 0x040000B3 RID: 179
		Temp,
		// Token: 0x040000B4 RID: 180
		TempJob,
		// Token: 0x040000B5 RID: 181
		Persistent,
		// Token: 0x040000B6 RID: 182
		AudioKernel,
		// Token: 0x040000B7 RID: 183
		FirstUserIndex = 64
	}
}
