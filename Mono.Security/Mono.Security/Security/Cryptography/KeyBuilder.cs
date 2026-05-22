using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200005D RID: 93
	public sealed class KeyBuilder
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000E3ED File Offset: 0x0000C5ED
		private static RandomNumberGenerator Rng
		{
			get
			{
				if (KeyBuilder.rng == null)
				{
					KeyBuilder.rng = RandomNumberGenerator.Create();
				}
				return KeyBuilder.rng;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000E408 File Offset: 0x0000C608
		public static byte[] Key(int size)
		{
			byte[] array = new byte[size];
			KeyBuilder.Rng.GetBytes(array);
			return array;
		}

		// Token: 0x0400026A RID: 618
		private static RandomNumberGenerator rng;
	}
}
