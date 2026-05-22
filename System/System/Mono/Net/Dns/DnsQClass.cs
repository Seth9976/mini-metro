using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000092 RID: 146
	internal enum DnsQClass : ushort
	{
		// Token: 0x040001FC RID: 508
		Internet = 1,
		// Token: 0x040001FD RID: 509
		IN = 1,
		// Token: 0x040001FE RID: 510
		CSNET,
		// Token: 0x040001FF RID: 511
		CS = 2,
		// Token: 0x04000200 RID: 512
		CHAOS,
		// Token: 0x04000201 RID: 513
		CH = 3,
		// Token: 0x04000202 RID: 514
		Hesiod,
		// Token: 0x04000203 RID: 515
		HS = 4,
		// Token: 0x04000204 RID: 516
		None = 254,
		// Token: 0x04000205 RID: 517
		Any
	}
}
