using System;

namespace Mono.Btls
{
	// Token: 0x020000E1 RID: 225
	[Flags]
	internal enum MonoBtlsX509TrustKind
	{
		// Token: 0x0400039C RID: 924
		DEFAULT = 0,
		// Token: 0x0400039D RID: 925
		TRUST_CLIENT = 1,
		// Token: 0x0400039E RID: 926
		TRUST_SERVER = 2,
		// Token: 0x0400039F RID: 927
		TRUST_ALL = 4,
		// Token: 0x040003A0 RID: 928
		REJECT_CLIENT = 32,
		// Token: 0x040003A1 RID: 929
		REJECT_SERVER = 64,
		// Token: 0x040003A2 RID: 930
		REJECT_ALL = 128
	}
}
