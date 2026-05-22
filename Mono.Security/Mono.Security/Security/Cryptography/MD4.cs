using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200005F RID: 95
	public abstract class MD4 : HashAlgorithm
	{
		// Token: 0x06000286 RID: 646 RVA: 0x0000E9EA File Offset: 0x0000CBEA
		protected MD4()
		{
			this.HashSizeValue = 128;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000E9FD File Offset: 0x0000CBFD
		public new static MD4 Create()
		{
			return MD4.Create("MD4");
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		public new static MD4 Create(string hashName)
		{
			object obj = CryptoConfig.CreateFromName(hashName);
			if (obj == null)
			{
				obj = new MD4Managed();
			}
			return (MD4)obj;
		}
	}
}
