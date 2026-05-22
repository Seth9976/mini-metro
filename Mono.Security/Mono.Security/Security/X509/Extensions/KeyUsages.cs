using System;

namespace Mono.Security.X509.Extensions
{
	// Token: 0x0200003E RID: 62
	[Flags]
	public enum KeyUsages
	{
		// Token: 0x040000D2 RID: 210
		digitalSignature = 128,
		// Token: 0x040000D3 RID: 211
		nonRepudiation = 64,
		// Token: 0x040000D4 RID: 212
		keyEncipherment = 32,
		// Token: 0x040000D5 RID: 213
		dataEncipherment = 16,
		// Token: 0x040000D6 RID: 214
		keyAgreement = 8,
		// Token: 0x040000D7 RID: 215
		keyCertSign = 4,
		// Token: 0x040000D8 RID: 216
		cRLSign = 2,
		// Token: 0x040000D9 RID: 217
		encipherOnly = 1,
		// Token: 0x040000DA RID: 218
		decipherOnly = 2048,
		// Token: 0x040000DB RID: 219
		none = 0
	}
}
