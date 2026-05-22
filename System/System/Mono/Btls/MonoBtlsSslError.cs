using System;

namespace Mono.Btls
{
	// Token: 0x020000C6 RID: 198
	internal enum MonoBtlsSslError
	{
		// Token: 0x0400030B RID: 779
		None,
		// Token: 0x0400030C RID: 780
		Ssl,
		// Token: 0x0400030D RID: 781
		WantRead,
		// Token: 0x0400030E RID: 782
		WantWrite,
		// Token: 0x0400030F RID: 783
		WantX509Lookup,
		// Token: 0x04000310 RID: 784
		Syscall,
		// Token: 0x04000311 RID: 785
		ZeroReturn,
		// Token: 0x04000312 RID: 786
		WantConnect,
		// Token: 0x04000313 RID: 787
		WantAccept,
		// Token: 0x04000314 RID: 788
		WantChannelIdLookup,
		// Token: 0x04000315 RID: 789
		PendingSession = 11,
		// Token: 0x04000316 RID: 790
		PendingCertificate,
		// Token: 0x04000317 RID: 791
		WantPrivateKeyOperation
	}
}
