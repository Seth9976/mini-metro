using System;
using System.IO;

namespace Mono.Security.Interface
{
	// Token: 0x0200004F RID: 79
	public static class CertificateValidationHelper
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000D914 File Offset: 0x0000BB14
		static CertificateValidationHelper()
		{
			if (File.Exists("/System/Library/Frameworks/Security.framework/Security"))
			{
				CertificateValidationHelper.noX509Chain = true;
				CertificateValidationHelper.supportsTrustAnchors = true;
				return;
			}
			CertificateValidationHelper.noX509Chain = false;
			CertificateValidationHelper.supportsTrustAnchors = false;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000D93B File Offset: 0x0000BB3B
		public static bool SupportsX509Chain
		{
			get
			{
				return !CertificateValidationHelper.noX509Chain;
			}
		}

		// Token: 0x0400012B RID: 299
		private static readonly bool noX509Chain;

		// Token: 0x0400012C RID: 300
		private static readonly bool supportsTrustAnchors;
	}
}
