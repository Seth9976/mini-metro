using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000008 RID: 8
	public static class RSACertificateExtensions
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00004190 File Offset: 0x00002390
		public static RSA GetRSAPublicKey(this X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return certificate.PublicKey.Key as RSA;
		}
	}
}
