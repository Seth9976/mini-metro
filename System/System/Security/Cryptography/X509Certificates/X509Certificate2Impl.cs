using System;
using System.Collections.Generic;
using System.Text;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000208 RID: 520
	internal abstract class X509Certificate2Impl : X509CertificateImpl
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000C40 RID: 3136
		public abstract IEnumerable<X509Extension> Extensions { get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000C41 RID: 3137
		public abstract X500DistinguishedName IssuerName { get; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000C42 RID: 3138
		// (set) Token: 0x06000C43 RID: 3139
		public abstract AsymmetricAlgorithm PrivateKey { get; set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000C44 RID: 3140
		public abstract string SignatureAlgorithm { get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000C45 RID: 3141
		public abstract X500DistinguishedName SubjectName { get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000C46 RID: 3142
		public abstract int Version { get; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000C47 RID: 3143
		internal abstract X509CertificateImplCollection IntermediateCertificates { get; }

		// Token: 0x06000C48 RID: 3144
		public abstract string GetNameInfo(X509NameType nameType, bool forIssuer);

		// Token: 0x06000C49 RID: 3145
		public abstract bool Verify(X509Certificate2 thisCertificate);

		// Token: 0x06000C4A RID: 3146
		public abstract void AppendPrivateKeyInfo(StringBuilder sb);

		// Token: 0x06000C4B RID: 3147 RVA: 0x0003AECA File Offset: 0x000390CA
		public sealed override X509CertificateImpl CopyWithPrivateKey(RSA privateKey)
		{
			X509Certificate2Impl x509Certificate2Impl = (X509Certificate2Impl)this.Clone();
			x509Certificate2Impl.PrivateKey = privateKey;
			return x509Certificate2Impl;
		}
	}
}
