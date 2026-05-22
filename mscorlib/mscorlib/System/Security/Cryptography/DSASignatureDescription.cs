using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003B9 RID: 953
	internal class DSASignatureDescription : SignatureDescription
	{
		// Token: 0x060020A3 RID: 8355 RVA: 0x0008355A File Offset: 0x0008175A
		public DSASignatureDescription()
		{
			base.KeyAlgorithm = "System.Security.Cryptography.DSACryptoServiceProvider";
			base.DigestAlgorithm = "System.Security.Cryptography.SHA1CryptoServiceProvider";
			base.FormatterAlgorithm = "System.Security.Cryptography.DSASignatureFormatter";
			base.DeformatterAlgorithm = "System.Security.Cryptography.DSASignatureDeformatter";
		}
	}
}
