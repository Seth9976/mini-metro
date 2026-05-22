using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x0200008A RID: 138
	internal static class SystemCertificateValidator
	{
		// Token: 0x06000207 RID: 519 RVA: 0x00008020 File Offset: 0x00006220
		static SystemCertificateValidator()
		{
			try
			{
				string environmentVariable = Environment.GetEnvironmentVariable("MONO_X509_REVOCATION_MODE");
				if (!string.IsNullOrEmpty(environmentVariable))
				{
					SystemCertificateValidator.revocation_mode = (X509RevocationMode)Enum.Parse(typeof(X509RevocationMode), environmentVariable, true);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000080A4 File Offset: 0x000062A4
		internal static bool NeedsChain(MonoTlsSettings settings)
		{
			return !SystemCertificateValidator.is_macosx || (CertificateValidationHelper.SupportsX509Chain && (settings == null || !settings.SkipSystemValidators || settings.CallbackNeedsCertificateChain));
		}

		// Token: 0x040001E3 RID: 483
		private static bool is_macosx = Environment.OSVersion.Platform != PlatformID.Win32NT && File.Exists("/System/Library/Frameworks/Security.framework/Security");

		// Token: 0x040001E4 RID: 484
		private static X509RevocationMode revocation_mode = X509RevocationMode.NoCheck;

		// Token: 0x040001E5 RID: 485
		private static X509KeyUsageFlags s_flags = X509KeyUsageFlags.KeyAgreement | X509KeyUsageFlags.KeyEncipherment | X509KeyUsageFlags.DigitalSignature;
	}
}
