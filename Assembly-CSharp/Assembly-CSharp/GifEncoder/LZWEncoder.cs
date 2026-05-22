using System;
using System.IO;

namespace GifEncoder
{
	// Token: 0x0200038C RID: 908
	public class LZWEncoder
	{
		// Token: 0x06002540 RID: 9536 RVA: 0x000E4728 File Offset: 0x000E2928
		public LZWEncoder(int width, int height, byte[] pixels, int color_depth)
		{
			this.imgW = width;
			this.imgH = height;
			this.pixAry = pixels;
			this.initCodeSize = Math.Max(2, color_depth);
			for (int i = 0; i < LZWEncoder.HSIZE; i++)
			{
				LZWEncoder.htab[i] = 0;
				LZWEncoder.codetab[i] = 0;
			}
			for (int j = 0; j < 256; j++)
			{
				LZWEncoder.accum[j] = 0;
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000E47BC File Offset: 0x000E29BC
		private void Add(byte c, Stream outs)
		{
			byte[] array = LZWEncoder.accum;
			int num = this.a_count;
			this.a_count = num + 1;
			array[num] = c;
			if (this.a_count >= 254)
			{
				this.Flush(outs);
			}
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000E47F5 File Offset: 0x000E29F5
		private void ClearTable(Stream outs)
		{
			this.ResetCodeTable(this.hsize);
			this.free_ent = this.ClearCode + 2;
			this.clear_flg = true;
			this.Output(this.ClearCode, outs);
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000E4828 File Offset: 0x000E2A28
		private void ResetCodeTable(int hsize)
		{
			for (int i = 0; i < hsize; i++)
			{
				LZWEncoder.htab[i] = -1;
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000E484C File Offset: 0x000E2A4C
		private void Compress(int init_bits, Stream outs)
		{
			this.g_init_bits = init_bits;
			this.clear_flg = false;
			this.n_bits = this.g_init_bits;
			this.maxcode = this.MaxCode(this.n_bits);
			this.ClearCode = 1 << init_bits - 1;
			this.EOFCode = this.ClearCode + 1;
			this.free_ent = this.ClearCode + 2;
			this.a_count = 0;
			int num = this.NextPixel();
			int num2 = 0;
			for (int i = this.hsize; i < 65536; i *= 2)
			{
				num2++;
			}
			num2 = 8 - num2;
			int num3 = this.hsize;
			this.ResetCodeTable(num3);
			this.Output(this.ClearCode, outs);
			int num4;
			while ((num4 = this.NextPixel()) != LZWEncoder.EOF)
			{
				int i = (num4 << this.maxbits) + num;
				int num5 = (num4 << num2) ^ num;
				if (LZWEncoder.htab[num5] == i)
				{
					num = LZWEncoder.codetab[num5];
				}
				else
				{
					if (LZWEncoder.htab[num5] >= 0)
					{
						int num6 = num3 - num5;
						if (num5 == 0)
						{
							num6 = 1;
						}
						for (;;)
						{
							if ((num5 -= num6) < 0)
							{
								num5 += num3;
							}
							if (LZWEncoder.htab[num5] == i)
							{
								break;
							}
							if (LZWEncoder.htab[num5] < 0)
							{
								goto IL_011B;
							}
						}
						num = LZWEncoder.codetab[num5];
						continue;
					}
					IL_011B:
					this.Output(num, outs);
					num = num4;
					if (this.free_ent < this.maxmaxcode)
					{
						int[] array = LZWEncoder.codetab;
						int num7 = num5;
						int num8 = this.free_ent;
						this.free_ent = num8 + 1;
						array[num7] = num8;
						LZWEncoder.htab[num5] = i;
					}
					else
					{
						this.ClearTable(outs);
					}
				}
			}
			this.Output(num, outs);
			this.Output(this.EOFCode, outs);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000E49E0 File Offset: 0x000E2BE0
		public void Encode(Stream os)
		{
			os.WriteByte(Convert.ToByte(this.initCodeSize));
			this.remaining = this.imgW * this.imgH;
			this.curPixel = 0;
			this.Compress(this.initCodeSize + 1, os);
			os.WriteByte(0);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000E4A2E File Offset: 0x000E2C2E
		private void Flush(Stream outs)
		{
			if (this.a_count > 0)
			{
				outs.WriteByte(Convert.ToByte(this.a_count));
				outs.Write(LZWEncoder.accum, 0, this.a_count);
				this.a_count = 0;
			}
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000E4A63 File Offset: 0x000E2C63
		private int MaxCode(int n_bits)
		{
			return (1 << n_bits) - 1;
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x000E4A70 File Offset: 0x000E2C70
		private int NextPixel()
		{
			if (this.remaining == 0)
			{
				return LZWEncoder.EOF;
			}
			this.remaining--;
			if (this.curPixel + 1 < this.pixAry.GetUpperBound(0))
			{
				byte[] array = this.pixAry;
				int num = this.curPixel;
				this.curPixel = num + 1;
				return array[num] & 255;
			}
			return 255;
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x000E4AD4 File Offset: 0x000E2CD4
		private void Output(int code, Stream outs)
		{
			this.cur_accum &= LZWEncoder.masks[this.cur_bits];
			if (this.cur_bits > 0)
			{
				this.cur_accum |= code << this.cur_bits;
			}
			else
			{
				this.cur_accum = code;
			}
			this.cur_bits += this.n_bits;
			while (this.cur_bits >= 8)
			{
				this.Add((byte)(this.cur_accum & 255), outs);
				this.cur_accum >>= 8;
				this.cur_bits -= 8;
			}
			if (this.free_ent > this.maxcode || this.clear_flg)
			{
				if (this.clear_flg)
				{
					this.maxcode = this.MaxCode(this.n_bits = this.g_init_bits);
					this.clear_flg = false;
				}
				else
				{
					this.n_bits++;
					if (this.n_bits == this.maxbits)
					{
						this.maxcode = this.maxmaxcode;
					}
					else
					{
						this.maxcode = this.MaxCode(this.n_bits);
					}
				}
			}
			if (code == this.EOFCode)
			{
				while (this.cur_bits > 0)
				{
					this.Add((byte)(this.cur_accum & 255), outs);
					this.cur_accum >>= 8;
					this.cur_bits -= 8;
				}
				this.Flush(outs);
			}
		}

		// Token: 0x040018EF RID: 6383
		private static readonly int EOF = -1;

		// Token: 0x040018F0 RID: 6384
		private int imgW;

		// Token: 0x040018F1 RID: 6385
		private int imgH;

		// Token: 0x040018F2 RID: 6386
		private byte[] pixAry;

		// Token: 0x040018F3 RID: 6387
		private int initCodeSize;

		// Token: 0x040018F4 RID: 6388
		private int remaining;

		// Token: 0x040018F5 RID: 6389
		private int curPixel;

		// Token: 0x040018F6 RID: 6390
		private static readonly int BITS = 12;

		// Token: 0x040018F7 RID: 6391
		private static readonly int HSIZE = 5003;

		// Token: 0x040018F8 RID: 6392
		private int n_bits;

		// Token: 0x040018F9 RID: 6393
		private int maxbits = LZWEncoder.BITS;

		// Token: 0x040018FA RID: 6394
		private int maxcode;

		// Token: 0x040018FB RID: 6395
		private int maxmaxcode = 1 << LZWEncoder.BITS;

		// Token: 0x040018FC RID: 6396
		private static int[] htab = new int[LZWEncoder.HSIZE];

		// Token: 0x040018FD RID: 6397
		private static int[] codetab = new int[LZWEncoder.HSIZE];

		// Token: 0x040018FE RID: 6398
		private int hsize = LZWEncoder.HSIZE;

		// Token: 0x040018FF RID: 6399
		private int free_ent;

		// Token: 0x04001900 RID: 6400
		private bool clear_flg;

		// Token: 0x04001901 RID: 6401
		private int g_init_bits;

		// Token: 0x04001902 RID: 6402
		private int ClearCode;

		// Token: 0x04001903 RID: 6403
		private int EOFCode;

		// Token: 0x04001904 RID: 6404
		private int cur_accum;

		// Token: 0x04001905 RID: 6405
		private int cur_bits;

		// Token: 0x04001906 RID: 6406
		private static int[] masks = new int[]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};

		// Token: 0x04001907 RID: 6407
		private int a_count;

		// Token: 0x04001908 RID: 6408
		private static byte[] accum = new byte[256];
	}
}
