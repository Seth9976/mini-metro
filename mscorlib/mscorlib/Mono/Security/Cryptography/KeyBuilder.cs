using System;
using System.Security.Cryptography;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200006A RID: 106
	internal sealed class KeyBuilder
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000ACA1 File Offset: 0x00008EA1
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

		// Token: 0x0600019C RID: 412 RVA: 0x0000ACBC File Offset: 0x00008EBC
		public static byte[] Key(int size)
		{
			byte[] array = new byte[size];
			KeyBuilder.Rng.GetBytes(array);
			return array;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public static byte[] IV(int size)
		{
			byte[] array = new byte[size];
			KeyBuilder.Rng.GetBytes(array);
			return array;
		}

		// Token: 0x040001DD RID: 477
		private static RandomNumberGenerator rng;
	}
}
