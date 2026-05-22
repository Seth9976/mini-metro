using System;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Specifies the format of an X.509 certificate. </summary>
	// Token: 0x020003D2 RID: 978
	public enum X509ContentType
	{
		/// <summary>An unknown X.509 certificate.  </summary>
		// Token: 0x0400106A RID: 4202
		Unknown,
		/// <summary>A single X.509 certificate.</summary>
		// Token: 0x0400106B RID: 4203
		Cert,
		/// <summary>A single serialized X.509 certificate. </summary>
		// Token: 0x0400106C RID: 4204
		SerializedCert,
		/// <summary>A PFX-formatted certificate. The Pfx value is identical to the Pkcs12 value.</summary>
		// Token: 0x0400106D RID: 4205
		Pfx,
		/// <summary>A PKCS #12–formatted certificate. The Pkcs12 value is identical to the Pfx value.</summary>
		// Token: 0x0400106E RID: 4206
		Pkcs12 = 3,
		/// <summary>A serialized store.</summary>
		// Token: 0x0400106F RID: 4207
		SerializedStore,
		/// <summary>A PKCS #7–formatted certificate.</summary>
		// Token: 0x04001070 RID: 4208
		Pkcs7,
		/// <summary>An Authenticode X.509 certificate. </summary>
		// Token: 0x04001071 RID: 4209
		Authenticode
	}
}
