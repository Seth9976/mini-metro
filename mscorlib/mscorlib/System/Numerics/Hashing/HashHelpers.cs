using System;

namespace System.Numerics.Hashing
{
	// Token: 0x02000682 RID: 1666
	internal static class HashHelpers
	{
		// Token: 0x060034BB RID: 13499 RVA: 0x000C70E7 File Offset: 0x000C52E7
		public static int Combine(int h1, int h2)
		{
			return (((h1 << 5) | (int)((uint)h1 >> 27)) + h1) ^ h2;
		}

		// Token: 0x04001C46 RID: 7238
		public static readonly int RandomSeed = new Random().Next(int.MinValue, int.MaxValue);
	}
}
