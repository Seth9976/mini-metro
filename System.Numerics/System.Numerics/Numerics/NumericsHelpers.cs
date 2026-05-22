using System;

namespace System.Numerics
{
	// Token: 0x02000006 RID: 6
	internal static class NumericsHelpers
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00003830 File Offset: 0x00001A30
		public static void DangerousMakeTwosComplement(uint[] d)
		{
			if (d != null && d.Length != 0)
			{
				d[0] = ~d[0] + 1U;
				int i = 1;
				while (d[i - 1] == 0U)
				{
					if (i >= d.Length)
					{
						break;
					}
					d[i] = ~d[i] + 1U;
					i++;
				}
				while (i < d.Length)
				{
					d[i] = ~d[i];
					i++;
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000387E File Offset: 0x00001A7E
		public static ulong MakeUlong(uint uHi, uint uLo)
		{
			return ((ulong)uHi << 32) | (ulong)uLo;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003888 File Offset: 0x00001A88
		public static uint Abs(int a)
		{
			uint num = (uint)(a >> 31);
			return (uint)((a ^ (int)num) - (int)num);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000389F File Offset: 0x00001A9F
		public static uint CombineHash(uint u1, uint u2)
		{
			return ((u1 << 7) | (u1 >> 25)) ^ u2;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000038AB File Offset: 0x00001AAB
		public static int CombineHash(int n1, int n2)
		{
			return (int)NumericsHelpers.CombineHash((uint)n1, (uint)n2);
		}
	}
}
