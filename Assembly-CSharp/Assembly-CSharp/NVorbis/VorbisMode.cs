using System;

namespace NVorbis
{
	// Token: 0x020004AE RID: 1198
	internal class VorbisMode
	{
		// Token: 0x06002F44 RID: 12100 RVA: 0x0010F680 File Offset: 0x0010D880
		internal static VorbisMode Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			VorbisMode vorbisMode = new VorbisMode(vorbis);
			vorbisMode.BlockFlag = packet.ReadBit();
			vorbisMode.WindowType = (int)packet.ReadBits(16);
			vorbisMode.TransformType = (int)packet.ReadBits(16);
			int num = (int)packet.ReadBits(8);
			if (vorbisMode.WindowType != 0 || vorbisMode.TransformType != 0 || num >= vorbis.Maps.Length)
			{
				throw new InvalidDataException();
			}
			vorbisMode.Mapping = vorbis.Maps[num];
			vorbisMode.BlockSize = (vorbisMode.BlockFlag ? vorbis.Block1Size : vorbis.Block0Size);
			if (vorbisMode.BlockFlag)
			{
				vorbisMode._windows = new float[4][];
				vorbisMode._windows[0] = new float[vorbis.Block1Size];
				vorbisMode._windows[1] = new float[vorbis.Block1Size];
				vorbisMode._windows[2] = new float[vorbis.Block1Size];
				vorbisMode._windows[3] = new float[vorbis.Block1Size];
			}
			else
			{
				vorbisMode._windows = new float[1][];
				vorbisMode._windows[0] = new float[vorbis.Block0Size];
			}
			vorbisMode.CalcWindows();
			return vorbisMode;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0010F79A File Offset: 0x0010D99A
		private VorbisMode(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x0010F7AC File Offset: 0x0010D9AC
		private void CalcWindows()
		{
			for (int i = 0; i < this._windows.Length; i++)
			{
				float[] array = this._windows[i];
				int num = (((i & 1) == 0) ? this._vorbis.Block0Size : this._vorbis.Block1Size) / 2;
				int blockSize = this.BlockSize;
				int num2 = (((i & 2) == 0) ? this._vorbis.Block0Size : this._vorbis.Block1Size) / 2;
				int num3 = blockSize / 4 - num / 2;
				int num4 = blockSize - blockSize / 4 - num2 / 2;
				for (int j = 0; j < num; j++)
				{
					float num5 = (float)Math.Sin(((double)j + 0.5) / (double)num * 1.5707963705062866);
					num5 *= num5;
					array[num3 + j] = (float)Math.Sin((double)(num5 * 1.5707964f));
				}
				for (int k = num3 + num; k < num4; k++)
				{
					array[k] = 1f;
				}
				for (int l = 0; l < num2; l++)
				{
					float num6 = (float)Math.Sin(((double)(num2 - l) - 0.5) / (double)num2 * 1.5707963705062866);
					num6 *= num6;
					array[num4 + l] = (float)Math.Sin((double)(num6 * 1.5707964f));
				}
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x0010F8F1 File Offset: 0x0010DAF1
		internal float[] GetWindow(bool prev, bool next)
		{
			if (this.BlockFlag)
			{
				if (next)
				{
					if (prev)
					{
						return this._windows[3];
					}
					return this._windows[2];
				}
				else if (prev)
				{
					return this._windows[1];
				}
			}
			return this._windows[0];
		}

		// Token: 0x04001F50 RID: 8016
		private const float M_PI = 3.1415927f;

		// Token: 0x04001F51 RID: 8017
		private const float M_PI2 = 1.5707964f;

		// Token: 0x04001F52 RID: 8018
		private VorbisStreamDecoder _vorbis;

		// Token: 0x04001F53 RID: 8019
		private float[][] _windows;

		// Token: 0x04001F54 RID: 8020
		internal bool BlockFlag;

		// Token: 0x04001F55 RID: 8021
		internal int WindowType;

		// Token: 0x04001F56 RID: 8022
		internal int TransformType;

		// Token: 0x04001F57 RID: 8023
		internal VorbisMapping Mapping;

		// Token: 0x04001F58 RID: 8024
		internal int BlockSize;
	}
}
