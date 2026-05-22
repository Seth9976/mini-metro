using System;
using System.Collections.Generic;

namespace NVorbis
{
	// Token: 0x02000499 RID: 1177
	internal class Mdct
	{
		// Token: 0x06002ED9 RID: 11993 RVA: 0x0010BA19 File Offset: 0x00109C19
		public static void Reverse(float[] samples, int sampleCount)
		{
			Mdct.GetSetup(sampleCount).CalcReverse(samples);
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x0010BA28 File Offset: 0x00109C28
		private static Mdct GetSetup(int n)
		{
			if (!Mdct._setupCache.ContainsKey(n))
			{
				Dictionary<int, Mdct> setupCache = Mdct._setupCache;
				lock (setupCache)
				{
					if (!Mdct._setupCache.ContainsKey(n))
					{
						Mdct._setupCache[n] = new Mdct(n);
					}
				}
			}
			return Mdct._setupCache[n];
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x0010BA98 File Offset: 0x00109C98
		private Mdct(int n)
		{
			this.n = n;
			this.n2 = n >> 1;
			this.n4 = this.n2 >> 1;
			this.n8 = this.n4 >> 1;
			this.ld = Utils.ilog(n) - 1;
			this.A = new float[this.n2];
			this.B = new float[this.n2];
			this.C = new float[this.n4];
			this.buf2 = new float[this.n2];
			int i;
			int num = (i = 0);
			while (i < this.n4)
			{
				this.A[num] = (float)Math.Cos((double)((float)(4 * i) * 3.1415927f / (float)n));
				this.A[num + 1] = (float)(-(float)Math.Sin((double)((float)(4 * i) * 3.1415927f / (float)n)));
				this.B[num] = (float)Math.Cos((double)((float)(num + 1) * 3.1415927f / (float)n / 2f)) * 0.5f;
				this.B[num + 1] = (float)Math.Sin((double)((float)(num + 1) * 3.1415927f / (float)n / 2f)) * 0.5f;
				i++;
				num += 2;
			}
			num = (i = 0);
			while (i < this.n8)
			{
				this.C[num] = (float)Math.Cos((double)((float)(2 * (num + 1)) * 3.1415927f / (float)n));
				this.C[num + 1] = (float)(-(float)Math.Sin((double)((float)(2 * (num + 1)) * 3.1415927f / (float)n)));
				i++;
				num += 2;
			}
			this.bitrev = new ushort[this.n8];
			for (int j = 0; j < this.n8; j++)
			{
				this.bitrev[j] = (ushort)(Utils.BitReverse((uint)j, this.ld - 3) << 2);
			}
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x0010BC64 File Offset: 0x00109E64
		private void CalcReverse(float[] buffer)
		{
			int i = this.n2 - 2;
			int num = 0;
			int num2 = 0;
			int num3 = this.n2;
			while (num2 != num3)
			{
				this.buf2[i + 1] = buffer[num2] * this.A[num] - buffer[num2 + 2] * this.A[num + 1];
				this.buf2[i] = buffer[num2] * this.A[num + 1] + buffer[num2 + 2] * this.A[num];
				i -= 2;
				num += 2;
				num2 += 4;
			}
			num2 = this.n2 - 3;
			while (i >= 0)
			{
				this.buf2[i + 1] = -buffer[num2 + 2] * this.A[num] - -buffer[num2] * this.A[num + 1];
				this.buf2[i] = -buffer[num2 + 2] * this.A[num + 1] + -buffer[num2] * this.A[num];
				i -= 2;
				num += 2;
				num2 -= 4;
			}
			float[] array = this.buf2;
			int j = this.n2 - 8;
			int num4 = this.n4;
			int num5 = 0;
			int num6 = this.n4;
			int num7 = 0;
			while (j >= 0)
			{
				float num8 = array[num4 + 1] - array[num5 + 1];
				float num9 = array[num4] - array[num5];
				buffer[num6 + 1] = array[num4 + 1] + array[num5 + 1];
				buffer[num6] = array[num4] + array[num5];
				buffer[num7 + 1] = num8 * this.A[j + 4] - num9 * this.A[j + 5];
				buffer[num7] = num9 * this.A[j + 4] + num8 * this.A[j + 5];
				num8 = array[num4 + 3] - array[num5 + 3];
				num9 = array[num4 + 2] - array[num5 + 2];
				buffer[num6 + 3] = array[num4 + 3] + array[num5 + 3];
				buffer[num6 + 2] = array[num4 + 2] + array[num5 + 2];
				buffer[num7 + 3] = num8 * this.A[j] - num9 * this.A[j + 1];
				buffer[num7 + 2] = num9 * this.A[j] + num8 * this.A[j + 1];
				j -= 8;
				num6 += 4;
				num7 += 4;
				num4 += 4;
				num5 += 4;
			}
			int num10 = this.n >> 4;
			int num11 = this.n2 - 1;
			int num12 = this.n4;
			this.step3_iter0_loop(num10, buffer, num11 - 0, -this.n8);
			this.step3_iter0_loop(this.n >> 4, buffer, this.n2 - 1 - this.n4, -this.n8);
			int num13 = this.n >> 5;
			int num14 = this.n2 - 1;
			int num15 = this.n8;
			this.step3_inner_r_loop(num13, buffer, num14 - 0, -(this.n >> 4), 16);
			this.step3_inner_r_loop(this.n >> 5, buffer, this.n2 - 1 - this.n8, -(this.n >> 4), 16);
			this.step3_inner_r_loop(this.n >> 5, buffer, this.n2 - 1 - this.n8 * 2, -(this.n >> 4), 16);
			this.step3_inner_r_loop(this.n >> 5, buffer, this.n2 - 1 - this.n8 * 3, -(this.n >> 4), 16);
			int k;
			for (k = 2; k < this.ld - 3 >> 1; k++)
			{
				int num16 = this.n >> k + 2;
				int num17 = num16 >> 1;
				int num18 = 1 << k + 1;
				for (int l = 0; l < num18; l++)
				{
					this.step3_inner_r_loop(this.n >> k + 4, buffer, this.n2 - 1 - num16 * l, -num17, 1 << k + 3);
				}
			}
			while (k < this.ld - 6)
			{
				int num19 = this.n >> k + 2;
				int num20 = 1 << k + 3;
				int num21 = num19 >> 1;
				int num22 = this.n >> k + 6;
				int num23 = 1 << k + 1;
				int num24 = this.n2 - 1;
				int num25 = 0;
				for (int m = num22; m > 0; m--)
				{
					this.step3_inner_s_loop(num23, buffer, num24, -num21, num25, num20, num19);
					num25 += num20 * 4;
					num24 -= 8;
				}
				k++;
			}
			this.step3_inner_s_loop_ld654(this.n >> 5, buffer, this.n2 - 1, this.n);
			int num26 = 0;
			int n = this.n4 - 4;
			int num27 = this.n2 - 4;
			while (n >= 0)
			{
				int num28 = (int)this.bitrev[num26];
				array[num27 + 3] = buffer[num28];
				array[num27 + 2] = buffer[num28 + 1];
				array[n + 3] = buffer[num28 + 2];
				array[n + 2] = buffer[num28 + 3];
				num28 = (int)this.bitrev[num26 + 1];
				array[num27 + 1] = buffer[num28];
				array[num27] = buffer[num28 + 1];
				array[n + 1] = buffer[num28 + 2];
				array[n] = buffer[num28 + 3];
				n -= 4;
				num27 -= 4;
				num26 += 2;
			}
			int num29 = 0;
			int num30 = 0;
			int num31 = this.n2 - 4;
			while (num30 < num31)
			{
				float num32 = array[num30] - array[num31 + 2];
				float num33 = array[num30 + 1] + array[num31 + 3];
				float num34 = this.C[num29 + 1] * num32 + this.C[num29] * num33;
				float num35 = this.C[num29 + 1] * num33 - this.C[num29] * num32;
				float num36 = array[num30] + array[num31 + 2];
				float num37 = array[num30 + 1] - array[num31 + 3];
				array[num30] = num36 + num34;
				array[num30 + 1] = num37 + num35;
				array[num31 + 2] = num36 - num34;
				array[num31 + 3] = num35 - num37;
				num32 = array[num30 + 2] - array[num31];
				num33 = array[num30 + 3] + array[num31 + 1];
				num34 = this.C[num29 + 3] * num32 + this.C[num29 + 2] * num33;
				num35 = this.C[num29 + 3] * num33 - this.C[num29 + 2] * num32;
				num36 = array[num30 + 2] + array[num31];
				num37 = array[num30 + 3] - array[num31 + 1];
				array[num30 + 2] = num36 + num34;
				array[num30 + 3] = num37 + num35;
				array[num31] = num36 - num34;
				array[num31 + 1] = num35 - num37;
				num29 += 4;
				num30 += 4;
				num31 -= 4;
			}
			int num38 = this.n2 - 8;
			int num39 = this.n2 - 8;
			int num40 = 0;
			int num41 = this.n2 - 4;
			int num42 = this.n2;
			int num43 = this.n - 4;
			while (num39 >= 0)
			{
				float num44 = this.buf2[num39 + 6] * this.B[num38 + 7] - this.buf2[num39 + 7] * this.B[num38 + 6];
				float num45 = -this.buf2[num39 + 6] * this.B[num38 + 6] - this.buf2[num39 + 7] * this.B[num38 + 7];
				buffer[num40] = num44;
				buffer[num41 + 3] = -num44;
				buffer[num42] = num45;
				buffer[num43 + 3] = num45;
				float num46 = this.buf2[num39 + 4] * this.B[num38 + 5] - this.buf2[num39 + 5] * this.B[num38 + 4];
				float num47 = -this.buf2[num39 + 4] * this.B[num38 + 4] - this.buf2[num39 + 5] * this.B[num38 + 5];
				buffer[num40 + 1] = num46;
				buffer[num41 + 2] = -num46;
				buffer[num42 + 1] = num47;
				buffer[num43 + 2] = num47;
				num44 = this.buf2[num39 + 2] * this.B[num38 + 3] - this.buf2[num39 + 3] * this.B[num38 + 2];
				num45 = -this.buf2[num39 + 2] * this.B[num38 + 2] - this.buf2[num39 + 3] * this.B[num38 + 3];
				buffer[num40 + 2] = num44;
				buffer[num41 + 1] = -num44;
				buffer[num42 + 2] = num45;
				buffer[num43 + 1] = num45;
				num46 = this.buf2[num39] * this.B[num38 + 1] - this.buf2[num39 + 1] * this.B[num38];
				num47 = -this.buf2[num39] * this.B[num38] - this.buf2[num39 + 1] * this.B[num38 + 1];
				buffer[num40 + 3] = num46;
				buffer[num41] = -num46;
				buffer[num42 + 3] = num47;
				buffer[num43] = num47;
				num38 -= 8;
				num39 -= 8;
				num40 += 4;
				num42 += 4;
				num41 -= 4;
				num43 -= 4;
			}
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x0010C548 File Offset: 0x0010A748
		private void step3_iter0_loop(int n, float[] e, int i_off, int k_off)
		{
			int num = i_off;
			int num2 = num + k_off;
			int num3 = 0;
			for (int i = n >> 2; i > 0; i--)
			{
				float num4 = e[num] - e[num2];
				float num5 = e[num - 1] - e[num2 - 1];
				e[num] += e[num2];
				e[num - 1] += e[num2 - 1];
				e[num2] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 1] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += 8;
				num4 = e[num - 2] - e[num2 - 2];
				num5 = e[num - 3] - e[num2 - 3];
				e[num - 2] += e[num2 - 2];
				e[num - 3] += e[num2 - 3];
				e[num2 - 2] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 3] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += 8;
				num4 = e[num - 4] - e[num2 - 4];
				num5 = e[num - 5] - e[num2 - 5];
				e[num - 4] += e[num2 - 4];
				e[num - 5] += e[num2 - 5];
				e[num2 - 4] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 5] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += 8;
				num4 = e[num - 6] - e[num2 - 6];
				num5 = e[num - 7] - e[num2 - 7];
				e[num - 6] += e[num2 - 6];
				e[num - 7] += e[num2 - 7];
				e[num2 - 6] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 7] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += 8;
				num -= 8;
				num2 -= 8;
			}
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x0010C768 File Offset: 0x0010A968
		private void step3_inner_r_loop(int lim, float[] e, int d0, int k_off, int k1)
		{
			int num = d0;
			int num2 = num + k_off;
			int num3 = 0;
			for (int i = lim >> 2; i > 0; i--)
			{
				float num4 = e[num] - e[num2];
				float num5 = e[num - 1] - e[num2 - 1];
				e[num] += e[num2];
				e[num - 1] += e[num2 - 1];
				e[num2] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 1] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += k1;
				num4 = e[num - 2] - e[num2 - 2];
				num5 = e[num - 3] - e[num2 - 3];
				e[num - 2] += e[num2 - 2];
				e[num - 3] += e[num2 - 3];
				e[num2 - 2] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 3] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += k1;
				num4 = e[num - 4] - e[num2 - 4];
				num5 = e[num - 5] - e[num2 - 5];
				e[num - 4] += e[num2 - 4];
				e[num - 5] += e[num2 - 5];
				e[num2 - 4] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 5] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += k1;
				num4 = e[num - 6] - e[num2 - 6];
				num5 = e[num - 7] - e[num2 - 7];
				e[num - 6] += e[num2 - 6];
				e[num - 7] += e[num2 - 7];
				e[num2 - 6] = num4 * this.A[num3] - num5 * this.A[num3 + 1];
				e[num2 - 7] = num5 * this.A[num3] + num4 * this.A[num3 + 1];
				num3 += k1;
				num -= 8;
				num2 -= 8;
			}
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x0010C994 File Offset: 0x0010AB94
		private void step3_inner_s_loop(int n, float[] e, int i_off, int k_off, int a, int a_off, int k0)
		{
			float num = this.A[a];
			float num2 = this.A[a + 1];
			float num3 = this.A[a + a_off];
			float num4 = this.A[a + a_off + 1];
			float num5 = this.A[a + a_off * 2];
			float num6 = this.A[a + a_off * 2 + 1];
			float num7 = this.A[a + a_off * 3];
			float num8 = this.A[a + a_off * 3 + 1];
			int num9 = i_off;
			int num10 = num9 + k_off;
			for (int i = n; i > 0; i--)
			{
				float num11 = e[num9] - e[num10];
				float num12 = e[num9 - 1] - e[num10 - 1];
				e[num9] += e[num10];
				e[num9 - 1] += e[num10 - 1];
				e[num10] = num11 * num - num12 * num2;
				e[num10 - 1] = num12 * num + num11 * num2;
				num11 = e[num9 - 2] - e[num10 - 2];
				num12 = e[num9 - 3] - e[num10 - 3];
				e[num9 - 2] += e[num10 - 2];
				e[num9 - 3] += e[num10 - 3];
				e[num10 - 2] = num11 * num3 - num12 * num4;
				e[num10 - 3] = num12 * num3 + num11 * num4;
				num11 = e[num9 - 4] - e[num10 - 4];
				num12 = e[num9 - 5] - e[num10 - 5];
				e[num9 - 4] += e[num10 - 4];
				e[num9 - 5] += e[num10 - 5];
				e[num10 - 4] = num11 * num5 - num12 * num6;
				e[num10 - 5] = num12 * num5 + num11 * num6;
				num11 = e[num9 - 6] - e[num10 - 6];
				num12 = e[num9 - 7] - e[num10 - 7];
				e[num9 - 6] += e[num10 - 6];
				e[num9 - 7] += e[num10 - 7];
				e[num10 - 6] = num11 * num7 - num12 * num8;
				e[num10 - 7] = num12 * num7 + num11 * num8;
				num9 -= k0;
				num10 -= k0;
			}
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x0010CBD4 File Offset: 0x0010ADD4
		private void step3_inner_s_loop_ld654(int n, float[] e, int i_off, int base_n)
		{
			int num = base_n >> 3;
			float num2 = this.A[num];
			int i = i_off;
			int num3 = i - 16 * n;
			while (i > num3)
			{
				float num4 = e[i] - e[i - 8];
				float num5 = e[i - 1] - e[i - 9];
				e[i] += e[i - 8];
				e[i - 1] += e[i - 9];
				e[i - 8] = num4;
				e[i - 9] = num5;
				num4 = e[i - 2] - e[i - 10];
				num5 = e[i - 3] - e[i - 11];
				e[i - 2] += e[i - 10];
				e[i - 3] += e[i - 11];
				e[i - 10] = (num4 + num5) * num2;
				e[i - 11] = (num5 - num4) * num2;
				num4 = e[i - 12] - e[i - 4];
				num5 = e[i - 5] - e[i - 13];
				e[i - 4] += e[i - 12];
				e[i - 5] += e[i - 13];
				e[i - 12] = num5;
				e[i - 13] = num4;
				num4 = e[i - 14] - e[i - 6];
				num5 = e[i - 7] - e[i - 15];
				e[i - 6] += e[i - 14];
				e[i - 7] += e[i - 15];
				e[i - 14] = (num4 + num5) * num2;
				e[i - 15] = (num4 - num5) * num2;
				this.iter_54(e, i);
				this.iter_54(e, i - 8);
				i -= 16;
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x0010CD70 File Offset: 0x0010AF70
		private void iter_54(float[] e, int z)
		{
			float num = e[z] - e[z - 4];
			float num2 = e[z] + e[z - 4];
			float num3 = e[z - 2] + e[z - 6];
			float num4 = e[z - 2] - e[z - 6];
			e[z] = num2 + num3;
			e[z - 2] = num2 - num3;
			float num5 = e[z - 3] - e[z - 7];
			e[z - 4] = num + num5;
			e[z - 6] = num - num5;
			float num6 = e[z - 1] - e[z - 5];
			float num7 = e[z - 1] + e[z - 5];
			float num8 = e[z - 3] + e[z - 7];
			e[z - 1] = num7 + num8;
			e[z - 3] = num7 - num8;
			e[z - 5] = num6 - num4;
			e[z - 7] = num6 + num4;
		}

		// Token: 0x04001EEE RID: 7918
		private const float M_PI = 3.1415927f;

		// Token: 0x04001EEF RID: 7919
		private static Dictionary<int, Mdct> _setupCache = new Dictionary<int, Mdct>(2);

		// Token: 0x04001EF0 RID: 7920
		private int n;

		// Token: 0x04001EF1 RID: 7921
		private int n2;

		// Token: 0x04001EF2 RID: 7922
		private int n4;

		// Token: 0x04001EF3 RID: 7923
		private int n8;

		// Token: 0x04001EF4 RID: 7924
		private int ld;

		// Token: 0x04001EF5 RID: 7925
		private float[] A;

		// Token: 0x04001EF6 RID: 7926
		private float[] B;

		// Token: 0x04001EF7 RID: 7927
		private float[] C;

		// Token: 0x04001EF8 RID: 7928
		private float[] buf2;

		// Token: 0x04001EF9 RID: 7929
		private ushort[] bitrev;
	}
}
