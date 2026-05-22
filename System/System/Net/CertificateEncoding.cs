using System;

namespace System.Net
{
	// Token: 0x02000470 RID: 1136
	internal enum CertificateEncoding
	{
		// Token: 0x0400121F RID: 4639
		Zero,
		// Token: 0x04001220 RID: 4640
		X509AsnEncoding,
		// Token: 0x04001221 RID: 4641
		X509NdrEncoding,
		// Token: 0x04001222 RID: 4642
		Pkcs7AsnEncoding = 65536,
		// Token: 0x04001223 RID: 4643
		Pkcs7NdrEncoding = 131072,
		// Token: 0x04001224 RID: 4644
		AnyAsnEncoding = 65537
	}
}
