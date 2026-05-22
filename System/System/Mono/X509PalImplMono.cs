using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32.SafeHandles;

namespace Mono
{
	// Token: 0x02000022 RID: 34
	internal class X509PalImplMono : X509PalImpl
	{
		// Token: 0x0600005E RID: 94 RVA: 0x0000286E File Offset: 0x00000A6E
		public override X509CertificateImpl Import(byte[] data)
		{
			return base.ImportFallback(data);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002877 File Offset: 0x00000A77
		public override X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			return base.ImportFallback(data, password, keyStorageFlags);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002882 File Offset: 0x00000A82
		public override X509Certificate2Impl Import(X509Certificate cert)
		{
			return null;
		}
	}
}
