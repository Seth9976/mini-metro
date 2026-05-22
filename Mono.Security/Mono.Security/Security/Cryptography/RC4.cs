using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000065 RID: 101
	public abstract class RC4 : SymmetricAlgorithm
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0000FE19 File Offset: 0x0000E019
		public RC4()
		{
			this.KeySizeValue = 128;
			this.BlockSizeValue = 64;
			this.FeedbackSizeValue = this.BlockSizeValue;
			this.LegalBlockSizesValue = RC4.s_legalBlockSizes;
			this.LegalKeySizesValue = RC4.s_legalKeySizes;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000FE56 File Offset: 0x0000E056
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00002945 File Offset: 0x00000B45
		public override byte[] IV
		{
			get
			{
				return new byte[0];
			}
			set
			{
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000FE5E File Offset: 0x0000E05E
		public new static RC4 Create()
		{
			return RC4.Create("RC4");
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000FE6C File Offset: 0x0000E06C
		public new static RC4 Create(string algName)
		{
			object obj = CryptoConfig.CreateFromName(algName);
			if (obj == null)
			{
				obj = new ARC4Managed();
			}
			return (RC4)obj;
		}

		// Token: 0x04000285 RID: 645
		private static KeySizes[] s_legalBlockSizes = new KeySizes[]
		{
			new KeySizes(64, 64, 0)
		};

		// Token: 0x04000286 RID: 646
		private static KeySizes[] s_legalKeySizes = new KeySizes[]
		{
			new KeySizes(40, 2048, 8)
		};
	}
}
