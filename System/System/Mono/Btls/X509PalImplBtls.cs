using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32.SafeHandles;
using Mono.Security.Interface;

namespace Mono.Btls
{
	// Token: 0x020000E6 RID: 230
	internal class X509PalImplBtls : X509PalImpl
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x0000E150 File Offset: 0x0000C350
		public X509PalImplBtls(MonoTlsProvider provider)
		{
			this.Provider = (MonoBtlsProvider)provider;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000E164 File Offset: 0x0000C364
		private MonoBtlsProvider Provider { get; }

		// Token: 0x0600043B RID: 1083 RVA: 0x0000E16C File Offset: 0x0000C36C
		public override X509CertificateImpl Import(byte[] data)
		{
			return this.Provider.GetNativeCertificate(data, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000E17C File Offset: 0x0000C37C
		public override X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			return this.Provider.GetNativeCertificate(data, password, keyStorageFlags);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000E18C File Offset: 0x0000C38C
		public override X509Certificate2Impl Import(X509Certificate cert)
		{
			return this.Provider.GetNativeCertificate(cert);
		}
	}
}
