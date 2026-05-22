using System;

namespace Mono
{
	// Token: 0x0200002C RID: 44
	[Flags]
	internal enum CertificateImportFlags
	{
		// Token: 0x040000F0 RID: 240
		None = 0,
		// Token: 0x040000F1 RID: 241
		DisableNativeBackend = 1,
		// Token: 0x040000F2 RID: 242
		DisableAutomaticFallback = 2
	}
}
