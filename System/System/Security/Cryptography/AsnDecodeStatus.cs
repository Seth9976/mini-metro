using System;

namespace System.Security.Cryptography
{
	// Token: 0x020001F4 RID: 500
	internal enum AsnDecodeStatus
	{
		// Token: 0x040008AB RID: 2219
		NotDecoded = -1,
		// Token: 0x040008AC RID: 2220
		Ok,
		// Token: 0x040008AD RID: 2221
		BadAsn,
		// Token: 0x040008AE RID: 2222
		BadTag,
		// Token: 0x040008AF RID: 2223
		BadLength,
		// Token: 0x040008B0 RID: 2224
		InformationNotAvailable
	}
}
