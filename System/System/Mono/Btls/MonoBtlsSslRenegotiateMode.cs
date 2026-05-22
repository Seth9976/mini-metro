using System;

namespace Mono.Btls
{
	// Token: 0x020000C7 RID: 199
	[Flags]
	internal enum MonoBtlsSslRenegotiateMode
	{
		// Token: 0x04000319 RID: 793
		NEVER = 0,
		// Token: 0x0400031A RID: 794
		ONCE = 1,
		// Token: 0x0400031B RID: 795
		FREELY = 2,
		// Token: 0x0400031C RID: 796
		IGNORE = 3
	}
}
