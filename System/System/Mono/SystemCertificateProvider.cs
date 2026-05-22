using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using Mono.Btls;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono
{
	// Token: 0x0200001F RID: 31
	internal class SystemCertificateProvider : ISystemCertificateProvider
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000025D4 File Offset: 0x000007D4
		private static X509PalImpl GetX509Pal()
		{
			MonoTlsProvider monoTlsProvider = SystemCertificateProvider.provider;
			Guid? guid = ((monoTlsProvider != null) ? new Guid?(monoTlsProvider.ID) : null);
			Guid btlsId = Mono.Net.Security.MonoTlsProviderFactory.BtlsId;
			if (guid != null && (guid == null || guid.GetValueOrDefault() == btlsId))
			{
				return new X509PalImplBtls(SystemCertificateProvider.provider);
			}
			return new X509PalImplMono();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002640 File Offset: 0x00000840
		private static void EnsureInitialized()
		{
			object obj = SystemCertificateProvider.syncRoot;
			lock (obj)
			{
				if (Interlocked.CompareExchange(ref SystemCertificateProvider.initialized, 1, 0) == 0)
				{
					SystemCertificateProvider.provider = Mono.Security.Interface.MonoTlsProviderFactory.GetProvider();
					SystemCertificateProvider.x509pal = SystemCertificateProvider.GetX509Pal();
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000026A0 File Offset: 0x000008A0
		public X509PalImpl X509Pal
		{
			get
			{
				SystemCertificateProvider.EnsureInitialized();
				return SystemCertificateProvider.x509pal;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000026AC File Offset: 0x000008AC
		public X509CertificateImpl Import(byte[] data, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			if (data == null || data.Length == 0)
			{
				return null;
			}
			if ((importFlags & CertificateImportFlags.DisableNativeBackend) == CertificateImportFlags.None)
			{
				X509CertificateImpl x509CertificateImpl = this.X509Pal.Import(data);
				if (x509CertificateImpl != null)
				{
					return x509CertificateImpl;
				}
			}
			if ((importFlags & CertificateImportFlags.DisableAutomaticFallback) != CertificateImportFlags.None)
			{
				return null;
			}
			return this.X509Pal.ImportFallback(data);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000026EE File Offset: 0x000008EE
		X509CertificateImpl ISystemCertificateProvider.Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags)
		{
			return this.Import(data, password, keyStorageFlags, importFlags);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000026FC File Offset: 0x000008FC
		public X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			if (data == null || data.Length == 0)
			{
				return null;
			}
			if ((importFlags & CertificateImportFlags.DisableNativeBackend) == CertificateImportFlags.None)
			{
				X509Certificate2Impl x509Certificate2Impl = this.X509Pal.Import(data, password, keyStorageFlags);
				if (x509Certificate2Impl != null)
				{
					return x509Certificate2Impl;
				}
			}
			if ((importFlags & CertificateImportFlags.DisableAutomaticFallback) != CertificateImportFlags.None)
			{
				return null;
			}
			return this.X509Pal.ImportFallback(data, password, keyStorageFlags);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002744 File Offset: 0x00000944
		X509CertificateImpl ISystemCertificateProvider.Import(X509Certificate cert, CertificateImportFlags importFlags)
		{
			return this.Import(cert, importFlags);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002750 File Offset: 0x00000950
		public X509Certificate2Impl Import(X509Certificate cert, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			if (cert.Impl == null)
			{
				return null;
			}
			X509Certificate2Impl x509Certificate2Impl = cert.Impl as X509Certificate2Impl;
			if (x509Certificate2Impl != null)
			{
				return (X509Certificate2Impl)x509Certificate2Impl.Clone();
			}
			if ((importFlags & CertificateImportFlags.DisableNativeBackend) == CertificateImportFlags.None)
			{
				x509Certificate2Impl = this.X509Pal.Import(cert);
				if (x509Certificate2Impl != null)
				{
					return x509Certificate2Impl;
				}
			}
			if ((importFlags & CertificateImportFlags.DisableAutomaticFallback) != CertificateImportFlags.None)
			{
				return null;
			}
			return this.X509Pal.ImportFallback(cert.GetRawCertData());
		}

		// Token: 0x040000AC RID: 172
		private static MonoTlsProvider provider;

		// Token: 0x040000AD RID: 173
		private static int initialized;

		// Token: 0x040000AE RID: 174
		private static X509PalImpl x509pal;

		// Token: 0x040000AF RID: 175
		private static object syncRoot = new object();
	}
}
