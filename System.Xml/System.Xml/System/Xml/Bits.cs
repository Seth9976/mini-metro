using System;

namespace System.Xml
{
	// Token: 0x0200000F RID: 15
	internal static class Bits
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002C58 File Offset: 0x00000E58
		public static int Count(uint num)
		{
			num = (num & Bits.MASK_0101010101010101) + ((num >> 1) & Bits.MASK_0101010101010101);
			num = (num & Bits.MASK_0011001100110011) + ((num >> 2) & Bits.MASK_0011001100110011);
			num = (num & Bits.MASK_0000111100001111) + ((num >> 4) & Bits.MASK_0000111100001111);
			num = (num & Bits.MASK_0000000011111111) + ((num >> 8) & Bits.MASK_0000000011111111);
			num = (num & Bits.MASK_1111111111111111) + (num >> 16);
			return (int)num;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public static int LeastPosition(uint num)
		{
			if (num == 0U)
			{
				return 0;
			}
			return Bits.Count(num ^ (num - 1U));
		}

		// Token: 0x04000021 RID: 33
		private static readonly uint MASK_0101010101010101 = 1431655765U;

		// Token: 0x04000022 RID: 34
		private static readonly uint MASK_0011001100110011 = 858993459U;

		// Token: 0x04000023 RID: 35
		private static readonly uint MASK_0000111100001111 = 252645135U;

		// Token: 0x04000024 RID: 36
		private static readonly uint MASK_0000000011111111 = 16711935U;

		// Token: 0x04000025 RID: 37
		private static readonly uint MASK_1111111111111111 = 65535U;
	}
}
