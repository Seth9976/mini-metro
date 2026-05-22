using System;

namespace Mono.Security.Interface
{
	// Token: 0x0200005A RID: 90
	[Flags]
	public enum TlsProtocols
	{
		// Token: 0x04000259 RID: 601
		Zero = 0,
		// Token: 0x0400025A RID: 602
		Tls10Client = 128,
		// Token: 0x0400025B RID: 603
		Tls10Server = 64,
		// Token: 0x0400025C RID: 604
		Tls10 = 192,
		// Token: 0x0400025D RID: 605
		Tls11Client = 512,
		// Token: 0x0400025E RID: 606
		Tls11Server = 256,
		// Token: 0x0400025F RID: 607
		Tls11 = 768,
		// Token: 0x04000260 RID: 608
		Tls12Client = 2048,
		// Token: 0x04000261 RID: 609
		Tls12Server = 1024,
		// Token: 0x04000262 RID: 610
		Tls12 = 3072,
		// Token: 0x04000263 RID: 611
		ClientMask = 2688,
		// Token: 0x04000264 RID: 612
		ServerMask = 1344
	}
}
