using System;

namespace Mono.Security.Interface
{
	// Token: 0x02000052 RID: 82
	[Flags]
	public enum MonoSslPolicyErrors
	{
		// Token: 0x0400023C RID: 572
		None = 0,
		// Token: 0x0400023D RID: 573
		RemoteCertificateNotAvailable = 1,
		// Token: 0x0400023E RID: 574
		RemoteCertificateNameMismatch = 2,
		// Token: 0x0400023F RID: 575
		RemoteCertificateChainErrors = 4
	}
}
