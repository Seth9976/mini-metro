using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x020003FC RID: 1020
	public class FloatFFT
	{
		// Token: 0x06002999 RID: 10649 RVA: 0x000FD3F8 File Offset: 0x000FB5F8
		public void init(uint logN)
		{
			this.m_logN = logN;
			this.m_N = 1U << (int)this.m_logN;
			this.m_X = new FloatFFT.FFTElement[this.m_N];
			for (uint num = 0U; num < this.m_N; num += 1U)
			{
				this.m_X[(int)num] = new FloatFFT.FFTElement();
			}
			for (uint num2 = 0U; num2 < this.m_N - 1U; num2 += 1U)
			{
				this.m_X[(int)num2].next = this.m_X[(int)(num2 + 1U)];
			}
			for (uint num3 = 0U; num3 < this.m_N; num3 += 1U)
			{
				this.m_X[(int)num3].revTgt = this.BitReverse(num3, logN);
			}
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000FD49C File Offset: 0x000FB69C
		public void run(float[] xRe, float[] xIm, bool inverse = false)
		{
			uint num = this.m_N >> 1;
			uint num2 = this.m_N >> 1;
			uint num3 = this.m_N;
			uint num4 = 1U;
			FloatFFT.FFTElement fftelement = this.m_X[0];
			uint num5 = 0U;
			float num6 = (inverse ? (1f / this.m_N) : 1f);
			while (fftelement != null)
			{
				fftelement.re = num6 * xRe[(int)num5];
				fftelement.im = num6 * xIm[(int)num5];
				fftelement = fftelement.next;
				num5 += 1U;
			}
			for (uint num7 = 0U; num7 < this.m_logN; num7 += 1U)
			{
				float num8 = num4 * 2f * 3.1415927f / this.m_N;
				if (!inverse)
				{
					num8 *= -1f;
				}
				float num9 = Mathf.Cos(num8);
				float num10 = Mathf.Sin(num8);
				for (uint num11 = 0U; num11 < this.m_N; num11 += num3)
				{
					FloatFFT.FFTElement fftelement2 = this.m_X[(int)num11];
					FloatFFT.FFTElement fftelement3 = this.m_X[(int)(num11 + num2)];
					float num12 = 1f;
					float num13 = 0f;
					for (uint num14 = 0U; num14 < num; num14 += 1U)
					{
						float re = fftelement2.re;
						float im = fftelement2.im;
						float num15 = fftelement3.re;
						float num16 = fftelement3.im;
						fftelement2.re = re + num15;
						fftelement2.im = im + num16;
						num15 = re - num15;
						num16 = im - num16;
						fftelement3.re = num15 * num12 - num16 * num13;
						fftelement3.im = num15 * num13 + num16 * num12;
						fftelement2 = fftelement2.next;
						fftelement3 = fftelement3.next;
						float num17 = num12;
						num12 = num12 * num9 - num13 * num10;
						num13 = num17 * num10 + num13 * num9;
					}
				}
				num >>= 1;
				num2 >>= 1;
				num3 >>= 1;
				num4 <<= 1;
			}
			for (fftelement = this.m_X[0]; fftelement != null; fftelement = fftelement.next)
			{
				uint revTgt = fftelement.revTgt;
				xRe[(int)revTgt] = fftelement.re;
				xIm[(int)revTgt] = fftelement.im;
			}
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000FD6AC File Offset: 0x000FB8AC
		private uint BitReverse(uint x, uint numBits)
		{
			uint num = 0U;
			for (uint num2 = 0U; num2 < numBits; num2 += 1U)
			{
				num <<= 1;
				num |= x & 1U;
				x >>= 1;
			}
			return num;
		}

		// Token: 0x04001C9A RID: 7322
		private uint m_logN;

		// Token: 0x04001C9B RID: 7323
		private uint m_N;

		// Token: 0x04001C9C RID: 7324
		private FloatFFT.FFTElement[] m_X;

		// Token: 0x020003FD RID: 1021
		private class FFTElement
		{
			// Token: 0x04001C9D RID: 7325
			public float re;

			// Token: 0x04001C9E RID: 7326
			public float im;

			// Token: 0x04001C9F RID: 7327
			public FloatFFT.FFTElement next;

			// Token: 0x04001CA0 RID: 7328
			public uint revTgt;
		}
	}
}
