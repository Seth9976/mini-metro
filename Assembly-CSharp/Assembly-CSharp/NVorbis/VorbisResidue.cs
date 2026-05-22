using System;
using System.Linq;

namespace NVorbis
{
	// Token: 0x020004B1 RID: 1201
	internal abstract class VorbisResidue
	{
		// Token: 0x06002F6C RID: 12140 RVA: 0x0010FE40 File Offset: 0x0010E040
		internal static VorbisResidue Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			int num = (int)packet.ReadBits(16);
			VorbisResidue vorbisResidue = null;
			switch (num)
			{
			case 0:
				vorbisResidue = new VorbisResidue.Residue0(vorbis);
				break;
			case 1:
				vorbisResidue = new VorbisResidue.Residue1(vorbis);
				break;
			case 2:
				vorbisResidue = new VorbisResidue.Residue2(vorbis);
				break;
			}
			if (vorbisResidue == null)
			{
				throw new InvalidDataException();
			}
			vorbisResidue.Init(packet);
			return vorbisResidue;
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x0010FE98 File Offset: 0x0010E098
		private static int icount(int v)
		{
			int num = 0;
			while (v != 0)
			{
				num += v & 1;
				v >>= 1;
			}
			return num;
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x0010FEB8 File Offset: 0x0010E0B8
		protected VorbisResidue(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
			this._residue = new float[this._vorbis._channels][];
			for (int i = 0; i < this._vorbis._channels; i++)
			{
				this._residue[i] = new float[this._vorbis.Block1Size];
			}
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x0010FF18 File Offset: 0x0010E118
		protected float[][] GetResidueBuffer(int channels)
		{
			float[][] array = this._residue;
			if (channels < this._vorbis._channels)
			{
				array = new float[channels][];
				Array.Copy(this._residue, array, channels);
			}
			for (int i = 0; i < channels; i++)
			{
				Array.Clear(array[i], 0, array[i].Length);
			}
			return array;
		}

		// Token: 0x06002F70 RID: 12144
		internal abstract float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize);

		// Token: 0x06002F71 RID: 12145
		protected abstract void Init(DataPacket packet);

		// Token: 0x04001F60 RID: 8032
		private VorbisStreamDecoder _vorbis;

		// Token: 0x04001F61 RID: 8033
		private float[][] _residue;

		// Token: 0x020004B2 RID: 1202
		private class Residue0 : VorbisResidue
		{
			// Token: 0x06002F72 RID: 12146 RVA: 0x0010FF69 File Offset: 0x0010E169
			internal Residue0(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F73 RID: 12147 RVA: 0x0010FF74 File Offset: 0x0010E174
			protected override void Init(DataPacket packet)
			{
				this._begin = (int)packet.ReadBits(24);
				this._end = (int)packet.ReadBits(24);
				this._partitionSize = (int)packet.ReadBits(24) + 1;
				this._classifications = (int)packet.ReadBits(6) + 1;
				this._classBook = this._vorbis.Books[(int)packet.ReadBits(8)];
				this._cascade = new int[this._classifications];
				int num = 0;
				for (int i = 0; i < this._classifications; i++)
				{
					int num2 = (int)packet.ReadBits(3);
					if (packet.ReadBit())
					{
						this._cascade[i] = ((int)packet.ReadBits(5) << 3) | num2;
					}
					else
					{
						this._cascade[i] = num2;
					}
					num += VorbisResidue.icount(this._cascade[i]);
				}
				int[] array = new int[num];
				for (int j = 0; j < num; j++)
				{
					array[j] = (int)packet.ReadBits(8);
					if (this._vorbis.Books[array[j]].MapType == 0)
					{
						throw new InvalidDataException();
					}
				}
				int entries = this._classBook.Entries;
				int k = this._classBook.Dimensions;
				int num3 = 1;
				while (k > 0)
				{
					num3 *= this._classifications;
					if (num3 > entries)
					{
						throw new InvalidDataException();
					}
					k--;
				}
				k = this._classBook.Dimensions;
				this._books = new VorbisCodebook[this._classifications][];
				num = 0;
				int num4 = 0;
				for (int l = 0; l < this._classifications; l++)
				{
					int num5 = Utils.ilog(this._cascade[l]);
					this._books[l] = new VorbisCodebook[num5];
					if (num5 > 0)
					{
						num4 = Math.Max(num4, num5);
						for (int m = 0; m < num5; m++)
						{
							if ((this._cascade[l] & (1 << m)) > 0)
							{
								this._books[l][m] = this._vorbis.Books[array[num++]];
							}
						}
					}
				}
				this._maxStages = num4;
				this._decodeMap = new int[num3][];
				for (int n = 0; n < num3; n++)
				{
					int num6 = n;
					int num7 = num3 / this._classifications;
					this._decodeMap[n] = new int[this._classBook.Dimensions];
					for (int num8 = 0; num8 < this._classBook.Dimensions; num8++)
					{
						int num9 = num6 / num7;
						num6 -= num9 * num7;
						num7 /= this._classifications;
						this._decodeMap[n][num8] = num9;
					}
				}
				this._entryCache = new int[this._partitionSize];
				this._partWordCache = new int[this._vorbis._channels][][];
				int num10 = ((this._end - this._begin) / this._partitionSize + this._classBook.Dimensions - 1) / this._classBook.Dimensions;
				for (int num11 = 0; num11 < this._vorbis._channels; num11++)
				{
					this._partWordCache[num11] = new int[num10][];
				}
			}

			// Token: 0x06002F74 RID: 12148 RVA: 0x00110284 File Offset: 0x0010E484
			internal override float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize)
			{
				float[][] residueBuffer = base.GetResidueBuffer(doNotDecode.Length);
				int num = ((this._end < blockSize / 2) ? this._end : (blockSize / 2)) - this._begin;
				if (num > 0 && doNotDecode.Contains(false))
				{
					int num2 = num / this._partitionSize;
					int num3 = (num2 + this._classBook.Dimensions - 1) / this._classBook.Dimensions;
					for (int i = 0; i < channels; i++)
					{
						Array.Clear(this._partWordCache[i], 0, num3);
					}
					for (int j = 0; j < this._maxStages; j++)
					{
						int k = 0;
						int num4 = 0;
						while (k < num2)
						{
							if (j == 0)
							{
								for (int l = 0; l < channels; l++)
								{
									int num5 = this._classBook.DecodeScalar(packet);
									if (num5 < 0 || num5 >= this._decodeMap.Length)
									{
										k = num2;
										j = this._maxStages;
										break;
									}
									this._partWordCache[l][num4] = this._decodeMap[num5];
								}
							}
							int num6 = 0;
							while (k < num2 && num6 < this._classBook.Dimensions)
							{
								int num7 = this._begin + k * this._partitionSize;
								for (int m = 0; m < channels; m++)
								{
									int num8 = this._partWordCache[m][num4][num6];
									if ((this._cascade[num8] & (1 << j)) != 0)
									{
										VorbisCodebook vorbisCodebook = this._books[num8][j];
										if (vorbisCodebook != null && this.WriteVectors(vorbisCodebook, packet, residueBuffer, m, num7, this._partitionSize))
										{
											k = num2;
											j = this._maxStages;
											break;
										}
									}
								}
								num6++;
								k++;
							}
							num4++;
						}
					}
				}
				return residueBuffer;
			}

			// Token: 0x06002F75 RID: 12149 RVA: 0x00110448 File Offset: 0x0010E648
			protected virtual bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				float[] array = residue[channel];
				int num = partitionSize / codebook.Dimensions;
				for (int i = 0; i < num; i++)
				{
					if ((this._entryCache[i] = codebook.DecodeScalar(packet)) == -1)
					{
						return true;
					}
				}
				for (int j = 0; j < codebook.Dimensions; j++)
				{
					int k = 0;
					while (k < num)
					{
						array[offset] += codebook[this._entryCache[k], j];
						k++;
						offset++;
					}
				}
				return false;
			}

			// Token: 0x04001F62 RID: 8034
			private int _begin;

			// Token: 0x04001F63 RID: 8035
			private int _end;

			// Token: 0x04001F64 RID: 8036
			private int _partitionSize;

			// Token: 0x04001F65 RID: 8037
			private int _classifications;

			// Token: 0x04001F66 RID: 8038
			private int _maxStages;

			// Token: 0x04001F67 RID: 8039
			private VorbisCodebook[][] _books;

			// Token: 0x04001F68 RID: 8040
			private VorbisCodebook _classBook;

			// Token: 0x04001F69 RID: 8041
			private int[] _cascade;

			// Token: 0x04001F6A RID: 8042
			private int[] _entryCache;

			// Token: 0x04001F6B RID: 8043
			private int[][] _decodeMap;

			// Token: 0x04001F6C RID: 8044
			private int[][][] _partWordCache;
		}

		// Token: 0x020004B3 RID: 1203
		private class Residue1 : VorbisResidue.Residue0
		{
			// Token: 0x06002F76 RID: 12150 RVA: 0x001104D0 File Offset: 0x0010E6D0
			internal Residue1(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F77 RID: 12151 RVA: 0x001104DC File Offset: 0x0010E6DC
			protected override bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				float[] array = residue[channel];
				int i = 0;
				while (i < partitionSize)
				{
					int num = codebook.DecodeScalar(packet);
					if (num == -1)
					{
						return true;
					}
					for (int j = 0; j < codebook.Dimensions; j++)
					{
						array[offset + i] += codebook[num, j];
						i++;
					}
				}
				return false;
			}
		}

		// Token: 0x020004B4 RID: 1204
		private class Residue2 : VorbisResidue.Residue0
		{
			// Token: 0x06002F78 RID: 12152 RVA: 0x001104D0 File Offset: 0x0010E6D0
			internal Residue2(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F79 RID: 12153 RVA: 0x00110531 File Offset: 0x0010E731
			internal override float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize)
			{
				this._channels = channels;
				return base.Decode(packet, doNotDecode, 1, blockSize * channels);
			}

			// Token: 0x06002F7A RID: 12154 RVA: 0x00110548 File Offset: 0x0010E748
			protected override bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				int num = 0;
				offset /= this._channels;
				int i = 0;
				while (i < partitionSize)
				{
					int num2 = codebook.DecodeScalar(packet);
					if (num2 == -1)
					{
						return true;
					}
					int j = 0;
					while (j < codebook.Dimensions)
					{
						residue[num][offset] += codebook[num2, j];
						if (++num == this._channels)
						{
							num = 0;
							offset++;
						}
						j++;
						i++;
					}
				}
				return false;
			}

			// Token: 0x04001F6D RID: 8045
			private int _channels;
		}
	}
}
