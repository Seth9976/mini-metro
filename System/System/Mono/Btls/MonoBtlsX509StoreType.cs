using System;

namespace Mono.Btls
{
	// Token: 0x020000E0 RID: 224
	internal enum MonoBtlsX509StoreType
	{
		// Token: 0x04000394 RID: 916
		Custom,
		// Token: 0x04000395 RID: 917
		MachineTrustedRoots,
		// Token: 0x04000396 RID: 918
		MachineIntermediateCA,
		// Token: 0x04000397 RID: 919
		MachineUntrusted,
		// Token: 0x04000398 RID: 920
		UserTrustedRoots,
		// Token: 0x04000399 RID: 921
		UserIntermediateCA,
		// Token: 0x0400039A RID: 922
		UserUntrusted
	}
}
