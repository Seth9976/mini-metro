using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace NVorbis
{
	// Token: 0x020004A0 RID: 1184
	internal static class Utils
	{
		// Token: 0x06002F0C RID: 12044 RVA: 0x0010DCFC File Offset: 0x0010BEFC
		internal static int ilog(int x)
		{
			int num = 0;
			while (x > 0)
			{
				num++;
				x >>= 1;
			}
			return num;
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x0010DD1B File Offset: 0x0010BF1B
		internal static uint BitReverse(uint n)
		{
			return Utils.BitReverse(n, 32);
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x0010DD28 File Offset: 0x0010BF28
		internal static uint BitReverse(uint n, int bits)
		{
			n = ((n & 2863311530U) >> 1) | ((n & 1431655765U) << 1);
			n = ((n & 3435973836U) >> 2) | ((n & 858993459U) << 2);
			n = ((n & 4042322160U) >> 4) | ((n & 252645135U) << 4);
			n = ((n & 4278255360U) >> 8) | ((n & 16711935U) << 8);
			return ((n >> 16) | (n << 16)) >> 32 - bits;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x0010DD9C File Offset: 0x0010BF9C
		internal static float ClipValue(float value, ref bool clipped)
		{
			Utils.FloatBits floatBits;
			floatBits.Bits = 0U;
			floatBits.Float = value;
			if ((floatBits.Bits & 2147483647U) > 1065353215U)
			{
				clipped = true;
				floatBits.Bits = 1065353215U | (floatBits.Bits & 2147483648U);
			}
			return floatBits.Float;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x0010DDF0 File Offset: 0x0010BFF0
		internal static float ConvertFromVorbisFloat32(uint bits)
		{
			int num = (int)bits >> 31;
			double num2 = (double)(((bits & 2145386496U) >> 21) - 788U);
			return (float)(((ulong)(bits & 2097151U) ^ (ulong)((long)num)) + (ulong)((long)(num & 1))) * (float)Math.Pow(2.0, num2);
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x0010DE38 File Offset: 0x0010C038
		internal static int Sum(Queue<int> queue)
		{
			int num = 0;
			for (int i = 0; i < queue.Count; i++)
			{
				int num2 = queue.Dequeue();
				num += num2;
				queue.Enqueue(num2);
			}
			return num;
		}

		// Token: 0x020004A1 RID: 1185
		[StructLayout(2)]
		private struct FloatBits
		{
			// Token: 0x04001F15 RID: 7957
			[FieldOffset(0)]
			public float Float;

			// Token: 0x04001F16 RID: 7958
			[FieldOffset(0)]
			public uint Bits;
		}
	}
}
