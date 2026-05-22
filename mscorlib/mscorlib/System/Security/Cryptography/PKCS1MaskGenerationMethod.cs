using System;
using System.Runtime.InteropServices;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	/// <summary>Computes masks according to PKCS #1 for use by key exchange algorithms.</summary>
	// Token: 0x0200039A RID: 922
	[ComVisible(true)]
	public class PKCS1MaskGenerationMethod : MaskGenerationMethod
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.PKCS1MaskGenerationMethod" /> class.</summary>
		// Token: 0x06001F77 RID: 8055 RVA: 0x0007B50B File Offset: 0x0007970B
		public PKCS1MaskGenerationMethod()
		{
			this.HashNameValue = "SHA1";
		}

		/// <summary>Gets or sets the name of the hash algorithm type to use for generating the mask.</summary>
		/// <returns>The name of the type that implements the hash algorithm to use for computing the mask.</returns>
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x0007B51E File Offset: 0x0007971E
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x0007B526 File Offset: 0x00079726
		public string HashName
		{
			get
			{
				return this.HashNameValue;
			}
			set
			{
				this.HashNameValue = value;
				if (this.HashNameValue == null)
				{
					this.HashNameValue = "SHA1";
				}
			}
		}

		/// <summary>Generates and returns a mask from the specified random seed of the specified length.</summary>
		/// <returns>A randomly generated mask whose length is equal to the <paramref name="cbReturn" /> parameter.</returns>
		/// <param name="rgbSeed">The random seed to use for computing the mask. </param>
		/// <param name="cbReturn">The length of the generated mask in bytes. </param>
		// Token: 0x06001F7A RID: 8058 RVA: 0x0007B542 File Offset: 0x00079742
		public override byte[] GenerateMask(byte[] rgbSeed, int cbReturn)
		{
			return PKCS1.MGF1(HashAlgorithm.Create(this.HashNameValue), rgbSeed, cbReturn);
		}

		// Token: 0x04000F73 RID: 3955
		private string HashNameValue;
	}
}
