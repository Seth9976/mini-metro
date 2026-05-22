using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003CF RID: 975
	internal static class CryptoConfigForwarder
	{
		// Token: 0x06002181 RID: 8577 RVA: 0x00089553 File Offset: 0x00087753
		internal static object CreateFromName(string name)
		{
			return CryptoConfig.CreateFromName(name);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0008955B File Offset: 0x0008775B
		internal static HashAlgorithm CreateDefaultHashAlgorithm()
		{
			return (HashAlgorithm)CryptoConfigForwarder.CreateFromName("System.Security.Cryptography.HashAlgorithm");
		}
	}
}
