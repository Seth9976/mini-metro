using System;
using Microsoft.Win32.SafeHandles;
using Mono;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003D6 RID: 982
	internal static class X509Helper
	{
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060021C9 RID: 8649 RVA: 0x00089F20 File Offset: 0x00088120
		private static ISystemCertificateProvider CertificateProvider
		{
			get
			{
				return DependencyInjector.SystemProvider.CertificateProvider;
			}
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x00089F2C File Offset: 0x0008812C
		public static X509CertificateImpl InitFromCertificate(X509Certificate cert)
		{
			return X509Helper.CertificateProvider.Import(cert, CertificateImportFlags.None);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x00089F3A File Offset: 0x0008813A
		public static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl)
		{
			if (impl == null)
			{
				return null;
			}
			return impl.Clone();
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x00089F47 File Offset: 0x00088147
		public static bool IsValid(X509CertificateImpl impl)
		{
			return impl != null && impl.IsValid;
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x00089F54 File Offset: 0x00088154
		internal static void ThrowIfContextInvalid(X509CertificateImpl impl)
		{
			if (!X509Helper.IsValid(impl))
			{
				throw X509Helper.GetInvalidContextException();
			}
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x00089F64 File Offset: 0x00088164
		internal static Exception GetInvalidContextException()
		{
			return new CryptographicException(Locale.GetText("Certificate instance is empty."));
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x00089F75 File Offset: 0x00088175
		public static X509CertificateImpl Import(byte[] rawData)
		{
			return X509Helper.CertificateProvider.Import(rawData, CertificateImportFlags.None);
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x00089F83 File Offset: 0x00088183
		public static X509CertificateImpl Import(byte[] rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			return X509Helper.CertificateProvider.Import(rawData, password, keyStorageFlags, CertificateImportFlags.None);
		}
	}
}
