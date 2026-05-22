using System;
using System.Collections.Generic;
using System.Linq;

namespace NVorbis
{
	// Token: 0x020004A4 RID: 1188
	internal abstract class VorbisFloor
	{
		// Token: 0x06002F1E RID: 12062 RVA: 0x0010E410 File Offset: 0x0010C610
		internal static VorbisFloor Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			int num = (int)packet.ReadBits(16);
			VorbisFloor vorbisFloor = null;
			if (num != 0)
			{
				if (num == 1)
				{
					vorbisFloor = new VorbisFloor.Floor1(vorbis);
				}
			}
			else
			{
				vorbisFloor = new VorbisFloor.Floor0(vorbis);
			}
			if (vorbisFloor == null)
			{
				throw new InvalidDataException();
			}
			vorbisFloor.Init(packet);
			return vorbisFloor;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x0010E453 File Offset: 0x0010C653
		protected VorbisFloor(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
		}

		// Token: 0x06002F20 RID: 12064
		protected abstract void Init(DataPacket packet);

		// Token: 0x06002F21 RID: 12065
		internal abstract VorbisFloor.PacketData UnpackPacket(DataPacket packet, int blockSize, int channel);

		// Token: 0x06002F22 RID: 12066
		internal abstract void Apply(VorbisFloor.PacketData packetData, float[] residue);

		// Token: 0x04001F21 RID: 7969
		private VorbisStreamDecoder _vorbis;

		// Token: 0x020004A5 RID: 1189
		internal abstract class PacketData
		{
			// Token: 0x17000B84 RID: 2948
			// (get) Token: 0x06002F23 RID: 12067
			protected abstract bool HasEnergy { get; }

			// Token: 0x17000B85 RID: 2949
			// (get) Token: 0x06002F24 RID: 12068 RVA: 0x0010E462 File Offset: 0x0010C662
			// (set) Token: 0x06002F25 RID: 12069 RVA: 0x0010E46A File Offset: 0x0010C66A
			internal bool ForceEnergy { get; set; }

			// Token: 0x17000B86 RID: 2950
			// (get) Token: 0x06002F26 RID: 12070 RVA: 0x0010E473 File Offset: 0x0010C673
			// (set) Token: 0x06002F27 RID: 12071 RVA: 0x0010E47B File Offset: 0x0010C67B
			internal bool ForceNoEnergy { get; set; }

			// Token: 0x17000B87 RID: 2951
			// (get) Token: 0x06002F28 RID: 12072 RVA: 0x0010E484 File Offset: 0x0010C684
			internal bool ExecuteChannel
			{
				get
				{
					return (this.ForceEnergy | this.HasEnergy) & !this.ForceNoEnergy;
				}
			}

			// Token: 0x04001F22 RID: 7970
			internal int BlockSize;
		}

		// Token: 0x020004A6 RID: 1190
		private class Floor0 : VorbisFloor
		{
			// Token: 0x06002F2A RID: 12074 RVA: 0x0010E49D File Offset: 0x0010C69D
			internal Floor0(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F2B RID: 12075 RVA: 0x0010E4A8 File Offset: 0x0010C6A8
			protected override void Init(DataPacket packet)
			{
				this._order = (int)packet.ReadBits(8);
				this._rate = (int)packet.ReadBits(16);
				this._bark_map_size = (int)packet.ReadBits(16);
				this._ampBits = (int)packet.ReadBits(6);
				this._ampOfs = (int)packet.ReadBits(8);
				this._books = new VorbisCodebook[(int)packet.ReadBits(4) + 1];
				if (this._order < 1 || this._rate < 1 || this._bark_map_size < 1 || this._books.Length == 0)
				{
					throw new InvalidDataException();
				}
				this._ampDiv = (1 << this._ampBits) - 1;
				for (int i = 0; i < this._books.Length; i++)
				{
					int num = (int)packet.ReadBits(8);
					if (num < 0 || num >= this._vorbis.Books.Length)
					{
						throw new InvalidDataException();
					}
					VorbisCodebook vorbisCodebook = this._vorbis.Books[num];
					if (vorbisCodebook.MapType == 0 || vorbisCodebook.Dimensions < 1)
					{
						throw new InvalidDataException();
					}
					this._books[i] = vorbisCodebook;
				}
				this._bookBits = Utils.ilog(this._books.Length);
				this._barkMaps = new Dictionary<int, int[]>();
				this._barkMaps[this._vorbis.Block0Size] = this.SynthesizeBarkCurve(this._vorbis.Block0Size / 2);
				this._barkMaps[this._vorbis.Block1Size] = this.SynthesizeBarkCurve(this._vorbis.Block1Size / 2);
				this._wMap = new Dictionary<int, float[]>();
				this._wMap[this._vorbis.Block0Size] = this.SynthesizeWDelMap(this._vorbis.Block0Size / 2);
				this._wMap[this._vorbis.Block1Size] = this.SynthesizeWDelMap(this._vorbis.Block1Size / 2);
				this._reusablePacketData = new VorbisFloor.Floor0.PacketData0[this._vorbis._channels];
				for (int j = 0; j < this._reusablePacketData.Length; j++)
				{
					this._reusablePacketData[j] = new VorbisFloor.Floor0.PacketData0
					{
						Coeff = new float[this._order + 1]
					};
				}
			}

			// Token: 0x06002F2C RID: 12076 RVA: 0x0010E6CC File Offset: 0x0010C8CC
			private int[] SynthesizeBarkCurve(int n)
			{
				float num = (float)this._bark_map_size / VorbisFloor.Floor0.toBARK((double)(this._rate / 2));
				int[] array = new int[n + 1];
				for (int i = 0; i < n - 1; i++)
				{
					array[i] = Math.Min(this._bark_map_size - 1, (int)Math.Floor((double)(VorbisFloor.Floor0.toBARK((double)((float)this._rate / 2f / (float)n * (float)i)) * num)));
				}
				array[n] = -1;
				return array;
			}

			// Token: 0x06002F2D RID: 12077 RVA: 0x0010E740 File Offset: 0x0010C940
			private static float toBARK(double lsp)
			{
				return (float)(13.1 * Math.Atan(0.00074 * lsp) + 2.24 * Math.Atan(1.85E-08 * lsp * lsp) + 0.0001 * lsp);
			}

			// Token: 0x06002F2E RID: 12078 RVA: 0x0010E794 File Offset: 0x0010C994
			private float[] SynthesizeWDelMap(int n)
			{
				float num = (float)(3.141592653589793 / (double)this._bark_map_size);
				float[] array = new float[n];
				for (int i = 0; i < n; i++)
				{
					array[i] = 2f * (float)Math.Cos((double)(num * (float)i));
				}
				return array;
			}

			// Token: 0x06002F2F RID: 12079 RVA: 0x0010E7DC File Offset: 0x0010C9DC
			internal override VorbisFloor.PacketData UnpackPacket(DataPacket packet, int blockSize, int channel)
			{
				VorbisFloor.Floor0.PacketData0 packetData = this._reusablePacketData[channel];
				packetData.BlockSize = blockSize;
				packetData.ForceEnergy = false;
				packetData.ForceNoEnergy = false;
				packetData.Amp = packet.ReadBits(this._ampBits);
				if (packetData.Amp > 0f)
				{
					Array.Clear(packetData.Coeff, 0, packetData.Coeff.Length);
					packetData.Amp = packetData.Amp / (float)this._ampDiv * (float)this._ampOfs;
					uint num = (uint)packet.ReadBits(this._bookBits);
					if ((ulong)num >= (ulong)((long)this._books.Length))
					{
						packetData.Amp = 0f;
						return packetData;
					}
					VorbisCodebook vorbisCodebook = this._books[(int)num];
					int i = 0;
					while (i < this._order)
					{
						int num2 = vorbisCodebook.DecodeScalar(packet);
						if (num2 == -1)
						{
							packetData.Amp = 0f;
							return packetData;
						}
						int num3 = 0;
						while (i < this._order && num3 < vorbisCodebook.Dimensions)
						{
							packetData.Coeff[i] = vorbisCodebook[num2, num3];
							num3++;
							i++;
						}
					}
					float num4 = 0f;
					int j = 0;
					while (j < this._order)
					{
						int num5 = 0;
						while (j < this._order && num5 < vorbisCodebook.Dimensions)
						{
							packetData.Coeff[j] += num4;
							j++;
							num5++;
						}
						num4 = packetData.Coeff[j - 1];
					}
				}
				return packetData;
			}

			// Token: 0x06002F30 RID: 12080 RVA: 0x0010E948 File Offset: 0x0010CB48
			internal override void Apply(VorbisFloor.PacketData packetData, float[] residue)
			{
				VorbisFloor.Floor0.PacketData0 packetData2 = packetData as VorbisFloor.Floor0.PacketData0;
				if (packetData2 == null)
				{
					throw new ArgumentException("Incorrect packet data!");
				}
				int num = packetData2.BlockSize / 2;
				if (packetData2.Amp > 0f)
				{
					int[] array = this._barkMaps[packetData2.BlockSize];
					float[] array2 = this._wMap[packetData2.BlockSize];
					int i;
					for (i = 0; i < this._order; i++)
					{
						packetData2.Coeff[i] = 2f * (float)Math.Cos((double)packetData2.Coeff[i]);
					}
					i = 0;
					while (i < num)
					{
						int num2 = array[i];
						float num3 = 0.5f;
						float num4 = 0.5f;
						float num5 = array2[num2];
						int j;
						for (j = 1; j < this._order; j += 2)
						{
							num4 *= num5 - packetData2.Coeff[j - 1];
							num3 *= num5 - packetData2.Coeff[j];
						}
						if (j == this._order)
						{
							num4 *= num5 - packetData2.Coeff[j - 1];
							num3 *= num3 * (4f - num5 * num5);
							num4 *= num4;
						}
						else
						{
							num3 *= num3 * (2f - num5);
							num4 *= num4 * (2f + num5);
						}
						num4 = packetData2.Amp / (float)Math.Sqrt((double)(num3 + num4)) - (float)this._ampOfs;
						num4 = (float)Math.Exp((double)(num4 * 0.11512925f));
						residue[i] *= num4;
						while (array[++i] == num2)
						{
							residue[i] *= num4;
						}
					}
					return;
				}
				Array.Clear(residue, 0, num);
			}

			// Token: 0x04001F25 RID: 7973
			private int _order;

			// Token: 0x04001F26 RID: 7974
			private int _rate;

			// Token: 0x04001F27 RID: 7975
			private int _bark_map_size;

			// Token: 0x04001F28 RID: 7976
			private int _ampBits;

			// Token: 0x04001F29 RID: 7977
			private int _ampOfs;

			// Token: 0x04001F2A RID: 7978
			private int _ampDiv;

			// Token: 0x04001F2B RID: 7979
			private VorbisCodebook[] _books;

			// Token: 0x04001F2C RID: 7980
			private int _bookBits;

			// Token: 0x04001F2D RID: 7981
			private Dictionary<int, float[]> _wMap;

			// Token: 0x04001F2E RID: 7982
			private Dictionary<int, int[]> _barkMaps;

			// Token: 0x04001F2F RID: 7983
			private VorbisFloor.Floor0.PacketData0[] _reusablePacketData;

			// Token: 0x020004A7 RID: 1191
			private class PacketData0 : VorbisFloor.PacketData
			{
				// Token: 0x17000B88 RID: 2952
				// (get) Token: 0x06002F31 RID: 12081 RVA: 0x0010EAFC File Offset: 0x0010CCFC
				protected override bool HasEnergy
				{
					get
					{
						return this.Amp > 0f;
					}
				}

				// Token: 0x04001F30 RID: 7984
				internal float[] Coeff;

				// Token: 0x04001F31 RID: 7985
				internal float Amp;
			}
		}

		// Token: 0x020004A8 RID: 1192
		private class Floor1 : VorbisFloor
		{
			// Token: 0x06002F33 RID: 12083 RVA: 0x0010EB13 File Offset: 0x0010CD13
			internal Floor1(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F34 RID: 12084 RVA: 0x0010EB38 File Offset: 0x0010CD38
			protected override void Init(DataPacket packet)
			{
				this._partitionClass = new int[(int)packet.ReadBits(5)];
				for (int i = 0; i < this._partitionClass.Length; i++)
				{
					this._partitionClass[i] = (int)packet.ReadBits(4);
				}
				int num = this._partitionClass.Max();
				this._classDimensions = new int[num + 1];
				this._classSubclasses = new int[num + 1];
				this._classMasterbooks = new VorbisCodebook[num + 1];
				this._classMasterBookIndex = new int[num + 1];
				this._subclassBooks = new VorbisCodebook[num + 1][];
				this._subclassBookIndex = new int[num + 1][];
				for (int j = 0; j <= num; j++)
				{
					this._classDimensions[j] = (int)packet.ReadBits(3) + 1;
					this._classSubclasses[j] = (int)packet.ReadBits(2);
					if (this._classSubclasses[j] > 0)
					{
						this._classMasterBookIndex[j] = (int)packet.ReadBits(8);
						this._classMasterbooks[j] = this._vorbis.Books[this._classMasterBookIndex[j]];
					}
					this._subclassBooks[j] = new VorbisCodebook[1 << this._classSubclasses[j]];
					this._subclassBookIndex[j] = new int[this._subclassBooks[j].Length];
					for (int k = 0; k < this._subclassBooks[j].Length; k++)
					{
						int num2 = (int)packet.ReadBits(8) - 1;
						if (num2 >= 0)
						{
							this._subclassBooks[j][k] = this._vorbis.Books[num2];
						}
						this._subclassBookIndex[j][k] = num2;
					}
				}
				this._multiplier = (int)packet.ReadBits(2);
				this._range = VorbisFloor.Floor1._rangeLookup[this._multiplier];
				this._yBits = VorbisFloor.Floor1._yBitsLookup[this._multiplier];
				this._multiplier++;
				int num3 = (int)packet.ReadBits(4);
				List<int> list = new List<int>();
				list.Add(0);
				list.Add(1 << num3);
				for (int l = 0; l < this._partitionClass.Length; l++)
				{
					int num4 = this._partitionClass[l];
					for (int m = 0; m < this._classDimensions[num4]; m++)
					{
						list.Add((int)packet.ReadBits(num3));
					}
				}
				this._xList = list.ToArray();
				this._lNeigh = new int[list.Count];
				this._hNeigh = new int[list.Count];
				this._sortIdx = new int[list.Count];
				this._sortIdx[0] = 0;
				this._sortIdx[1] = 1;
				for (int n = 2; n < this._lNeigh.Length; n++)
				{
					this._lNeigh[n] = 0;
					this._hNeigh[n] = 1;
					this._sortIdx[n] = n;
					for (int num5 = 2; num5 < n; num5++)
					{
						int num6 = this._xList[num5];
						if (num6 < this._xList[n])
						{
							if (num6 > this._xList[this._lNeigh[n]])
							{
								this._lNeigh[n] = num5;
							}
						}
						else if (num6 < this._xList[this._hNeigh[n]])
						{
							this._hNeigh[n] = num5;
						}
					}
				}
				for (int num7 = 0; num7 < this._sortIdx.Length - 1; num7++)
				{
					for (int num8 = num7 + 1; num8 < this._sortIdx.Length; num8++)
					{
						if (this._xList[num7] == this._xList[num8])
						{
							throw new InvalidDataException();
						}
						if (this._xList[this._sortIdx[num7]] > this._xList[this._sortIdx[num8]])
						{
							int num9 = this._sortIdx[num7];
							this._sortIdx[num7] = this._sortIdx[num8];
							this._sortIdx[num8] = num9;
						}
					}
				}
				this._reusablePacketData = new VorbisFloor.Floor1.PacketData1[this._vorbis._channels];
				for (int num10 = 0; num10 < this._reusablePacketData.Length; num10++)
				{
					this._reusablePacketData[num10] = new VorbisFloor.Floor1.PacketData1();
				}
			}

			// Token: 0x06002F35 RID: 12085 RVA: 0x0010EF50 File Offset: 0x0010D150
			internal override VorbisFloor.PacketData UnpackPacket(DataPacket packet, int blockSize, int channel)
			{
				VorbisFloor.Floor1.PacketData1 packetData = this._reusablePacketData[channel];
				packetData.BlockSize = blockSize;
				packetData.ForceEnergy = false;
				packetData.ForceNoEnergy = false;
				packetData.PostCount = 0;
				Array.Clear(packetData.Posts, 0, 64);
				if (packet.ReadBit())
				{
					int num = 2;
					packetData.Posts[0] = (int)packet.ReadBits(this._yBits);
					packetData.Posts[1] = (int)packet.ReadBits(this._yBits);
					for (int i = 0; i < this._partitionClass.Length; i++)
					{
						int num2 = this._partitionClass[i];
						int num3 = this._classDimensions[num2];
						int num4 = this._classSubclasses[num2];
						int num5 = (1 << num4) - 1;
						uint num6 = 0U;
						if (num4 > 0 && (num6 = (uint)this._classMasterbooks[num2].DecodeScalar(packet)) == 4294967295U)
						{
							num = 0;
							break;
						}
						for (int j = 0; j < num3; j++)
						{
							checked
							{
								VorbisCodebook vorbisCodebook = this._subclassBooks[num2][(int)((IntPtr)(unchecked((ulong)num6 & (ulong)((long)num5))))];
								num6 >>= num4;
								if (vorbisCodebook != null && (packetData.Posts[num] = vorbisCodebook.DecodeScalar(packet)) == -1)
								{
									num = 0;
									i = this._partitionClass.Length;
									break;
								}
							}
							num++;
						}
					}
					packetData.PostCount = num;
				}
				return packetData;
			}

			// Token: 0x06002F36 RID: 12086 RVA: 0x0010F08C File Offset: 0x0010D28C
			internal override void Apply(VorbisFloor.PacketData packetData, float[] residue)
			{
				VorbisFloor.Floor1.PacketData1 packetData2 = packetData as VorbisFloor.Floor1.PacketData1;
				if (packetData2 == null)
				{
					throw new ArgumentException("Incorrect packet data!", "packetData");
				}
				int num = packetData2.BlockSize / 2;
				if (packetData2.PostCount > 0)
				{
					bool[] array = this.UnwrapPosts(packetData2);
					int num2 = 0;
					int num3 = packetData2.Posts[0] * this._multiplier;
					for (int i = 1; i < packetData2.PostCount; i++)
					{
						int num4 = this._sortIdx[i];
						if (array[num4])
						{
							int num5 = this._xList[num4];
							int num6 = packetData2.Posts[num4] * this._multiplier;
							if (num2 < num)
							{
								this.RenderLineMulti(num2, num3, Math.Min(num5, num), num6, residue);
							}
							num2 = num5;
							num3 = num6;
						}
						if (num2 >= num)
						{
							break;
						}
					}
					if (num2 < num)
					{
						this.RenderLineMulti(num2, num3, num, num3, residue);
						return;
					}
				}
				else
				{
					Array.Clear(residue, 0, num);
				}
			}

			// Token: 0x06002F37 RID: 12087 RVA: 0x0010F164 File Offset: 0x0010D364
			private bool[] UnwrapPosts(VorbisFloor.Floor1.PacketData1 data)
			{
				Array.Clear(this._stepFlags, 2, 62);
				this._stepFlags[0] = true;
				this._stepFlags[1] = true;
				Array.Clear(this._finalY, 2, 62);
				this._finalY[0] = data.Posts[0];
				this._finalY[1] = data.Posts[1];
				for (int i = 2; i < data.PostCount; i++)
				{
					int num = this._lNeigh[i];
					int num2 = this._hNeigh[i];
					int num3 = this.RenderPoint(this._xList[num], this._finalY[num], this._xList[num2], this._finalY[num2], this._xList[i]);
					int num4 = data.Posts[i];
					int num5 = this._range - num3;
					int num6 = num3;
					int num7;
					if (num5 < num6)
					{
						num7 = num5 * 2;
					}
					else
					{
						num7 = num6 * 2;
					}
					if (num4 != 0)
					{
						this._stepFlags[num] = true;
						this._stepFlags[num2] = true;
						this._stepFlags[i] = true;
						if (num4 >= num7)
						{
							if (num5 > num6)
							{
								this._finalY[i] = num4 - num6 + num3;
							}
							else
							{
								this._finalY[i] = num3 - num4 + num5 - 1;
							}
						}
						else if (num4 % 2 == 1)
						{
							this._finalY[i] = num3 - (num4 + 1) / 2;
						}
						else
						{
							this._finalY[i] = num3 + num4 / 2;
						}
					}
					else
					{
						this._stepFlags[i] = false;
						this._finalY[i] = num3;
					}
				}
				for (int j = 0; j < data.PostCount; j++)
				{
					data.Posts[j] = this._finalY[j];
				}
				return this._stepFlags;
			}

			// Token: 0x06002F38 RID: 12088 RVA: 0x0010F2FC File Offset: 0x0010D4FC
			private int RenderPoint(int x0, int y0, int x1, int y1, int X)
			{
				int num = y1 - y0;
				int num2 = x1 - x0;
				int num3 = Math.Abs(num) * (X - x0) / num2;
				if (num < 0)
				{
					return y0 - num3;
				}
				return y0 + num3;
			}

			// Token: 0x06002F39 RID: 12089 RVA: 0x0010F32C File Offset: 0x0010D52C
			private void RenderLineMulti(int x0, int y0, int x1, int y1, float[] v)
			{
				int num = y1 - y0;
				int num2 = x1 - x0;
				int num3 = Math.Abs(num);
				int num4 = 1 - ((num >> 31) & 1) * 2;
				int num5 = num / num2;
				int num6 = x0;
				int num7 = y0;
				int num8 = -num2;
				v[x0] *= VorbisFloor.Floor1.inverse_dB_table[y0];
				num3 -= Math.Abs(num5) * num2;
				while (++num6 < x1)
				{
					num7 += num5;
					num8 += num3;
					if (num8 >= 0)
					{
						num8 -= num2;
						num7 += num4;
					}
					v[num6] *= VorbisFloor.Floor1.inverse_dB_table[num7];
				}
			}

			// Token: 0x04001F32 RID: 7986
			private int[] _partitionClass;

			// Token: 0x04001F33 RID: 7987
			private int[] _classDimensions;

			// Token: 0x04001F34 RID: 7988
			private int[] _classSubclasses;

			// Token: 0x04001F35 RID: 7989
			private int[] _xList;

			// Token: 0x04001F36 RID: 7990
			private int[] _classMasterBookIndex;

			// Token: 0x04001F37 RID: 7991
			private int[] _hNeigh;

			// Token: 0x04001F38 RID: 7992
			private int[] _lNeigh;

			// Token: 0x04001F39 RID: 7993
			private int[] _sortIdx;

			// Token: 0x04001F3A RID: 7994
			private int _multiplier;

			// Token: 0x04001F3B RID: 7995
			private int _range;

			// Token: 0x04001F3C RID: 7996
			private int _yBits;

			// Token: 0x04001F3D RID: 7997
			private VorbisCodebook[] _classMasterbooks;

			// Token: 0x04001F3E RID: 7998
			private VorbisCodebook[][] _subclassBooks;

			// Token: 0x04001F3F RID: 7999
			private int[][] _subclassBookIndex;

			// Token: 0x04001F40 RID: 8000
			private static int[] _rangeLookup = new int[] { 256, 128, 86, 64 };

			// Token: 0x04001F41 RID: 8001
			private static int[] _yBitsLookup = new int[] { 8, 7, 7, 6 };

			// Token: 0x04001F42 RID: 8002
			private VorbisFloor.Floor1.PacketData1[] _reusablePacketData;

			// Token: 0x04001F43 RID: 8003
			private bool[] _stepFlags = new bool[64];

			// Token: 0x04001F44 RID: 8004
			private int[] _finalY = new int[64];

			// Token: 0x04001F45 RID: 8005
			private static readonly float[] inverse_dB_table = new float[]
			{
				1.0649863E-07f, 1.1341951E-07f, 1.2079015E-07f, 1.2863978E-07f, 1.369995E-07f, 1.459025E-07f, 1.5538409E-07f, 1.6548181E-07f, 1.7623574E-07f, 1.8768856E-07f,
				1.998856E-07f, 2.128753E-07f, 2.2670913E-07f, 2.4144197E-07f, 2.5713223E-07f, 2.7384212E-07f, 2.9163792E-07f, 3.1059022E-07f, 3.307741E-07f, 3.5226967E-07f,
				3.7516213E-07f, 3.995423E-07f, 4.255068E-07f, 4.5315863E-07f, 4.8260745E-07f, 5.1397E-07f, 5.4737063E-07f, 5.829419E-07f, 6.208247E-07f, 6.611694E-07f,
				7.041359E-07f, 7.4989464E-07f, 7.98627E-07f, 8.505263E-07f, 9.057983E-07f, 9.646621E-07f, 1.0273513E-06f, 1.0941144E-06f, 1.1652161E-06f, 1.2409384E-06f,
				1.3215816E-06f, 1.4074654E-06f, 1.4989305E-06f, 1.5963394E-06f, 1.7000785E-06f, 1.8105592E-06f, 1.9282195E-06f, 2.053526E-06f, 2.1869757E-06f, 2.3290977E-06f,
				2.4804558E-06f, 2.6416496E-06f, 2.813319E-06f, 2.9961443E-06f, 3.1908505E-06f, 3.39821E-06f, 3.619045E-06f, 3.8542307E-06f, 4.1047006E-06f, 4.371447E-06f,
				4.6555283E-06f, 4.958071E-06f, 5.280274E-06f, 5.623416E-06f, 5.988857E-06f, 6.3780467E-06f, 6.7925284E-06f, 7.2339453E-06f, 7.704048E-06f, 8.2047E-06f,
				8.737888E-06f, 9.305725E-06f, 9.910464E-06f, 1.0554501E-05f, 1.1240392E-05f, 1.1970856E-05f, 1.2748789E-05f, 1.3577278E-05f, 1.4459606E-05f, 1.5399271E-05f,
				1.6400005E-05f, 1.7465769E-05f, 1.8600793E-05f, 1.9809577E-05f, 2.1096914E-05f, 2.2467912E-05f, 2.3928002E-05f, 2.5482977E-05f, 2.7139005E-05f, 2.890265E-05f,
				3.078091E-05f, 3.2781227E-05f, 3.4911533E-05f, 3.718028E-05f, 3.9596467E-05f, 4.2169668E-05f, 4.491009E-05f, 4.7828602E-05f, 5.0936775E-05f, 5.424693E-05f,
				5.7772202E-05f, 6.152657E-05f, 6.552491E-05f, 6.9783084E-05f, 7.4317984E-05f, 7.914758E-05f, 8.429104E-05f, 8.976875E-05f, 9.560242E-05f, 0.00010181521f,
				0.00010843174f, 0.00011547824f, 0.00012298267f, 0.00013097477f, 0.00013948625f, 0.00014855085f, 0.00015820454f, 0.00016848555f, 0.00017943469f, 0.00019109536f,
				0.00020351382f, 0.0002167393f, 0.00023082423f, 0.00024582449f, 0.00026179955f, 0.00027881275f, 0.00029693157f, 0.00031622787f, 0.00033677815f, 0.00035866388f,
				0.00038197188f, 0.00040679457f, 0.00043323037f, 0.0004613841f, 0.0004913675f, 0.00052329927f, 0.0005573062f, 0.0005935231f, 0.0006320936f, 0.0006731706f,
				0.000716917f, 0.0007635063f, 0.00081312325f, 0.00086596457f, 0.00092223985f, 0.0009821722f, 0.0010459992f, 0.0011139743f, 0.0011863665f, 0.0012634633f,
				0.0013455702f, 0.0014330129f, 0.0015261382f, 0.0016253153f, 0.0017309374f, 0.0018434235f, 0.0019632196f, 0.0020908006f, 0.0022266726f, 0.0023713743f,
				0.0025254795f, 0.0026895993f, 0.0028643848f, 0.0030505287f, 0.003248769f, 0.0034598925f, 0.0036847359f, 0.0039241905f, 0.0041792067f, 0.004450795f,
				0.004740033f, 0.005048067f, 0.0053761187f, 0.005725489f, 0.0060975635f, 0.0064938175f, 0.0069158226f, 0.0073652514f, 0.007843887f, 0.008353627f,
				0.008896492f, 0.009474637f, 0.010090352f, 0.01074608f, 0.011444421f, 0.012188144f, 0.012980198f, 0.013823725f, 0.014722068f, 0.015678791f,
				0.016697686f, 0.017782796f, 0.018938422f, 0.020169148f, 0.021479854f, 0.022875736f, 0.02436233f, 0.025945531f, 0.027631618f, 0.029427277f,
				0.031339627f, 0.03337625f, 0.035545226f, 0.037855156f, 0.0403152f, 0.042935107f, 0.045725275f, 0.048696756f, 0.05186135f, 0.05523159f,
				0.05882085f, 0.062643364f, 0.06671428f, 0.07104975f, 0.075666964f, 0.08058423f, 0.08582105f, 0.09139818f, 0.097337745f, 0.1036633f,
				0.11039993f, 0.11757434f, 0.12521498f, 0.13335215f, 0.14201812f, 0.15124726f, 0.16107617f, 0.1715438f, 0.18269168f, 0.19456401f,
				0.20720787f, 0.22067343f, 0.23501402f, 0.25028655f, 0.26655158f, 0.28387362f, 0.3023213f, 0.32196787f, 0.34289113f, 0.36517414f,
				0.3889052f, 0.41417846f, 0.44109413f, 0.4697589f, 0.50028646f, 0.53279793f, 0.5674221f, 0.6042964f, 0.64356697f, 0.6853896f,
				0.72993004f, 0.777365f, 0.8278826f, 0.88168305f, 0.9389798f, 1f
			};

			// Token: 0x020004A9 RID: 1193
			private class PacketData1 : VorbisFloor.PacketData
			{
				// Token: 0x17000B89 RID: 2953
				// (get) Token: 0x06002F3B RID: 12091 RVA: 0x0010F417 File Offset: 0x0010D617
				protected override bool HasEnergy
				{
					get
					{
						return this.PostCount > 0;
					}
				}

				// Token: 0x04001F46 RID: 8006
				public int[] Posts = new int[64];

				// Token: 0x04001F47 RID: 8007
				public int PostCount;
			}
		}
	}
}
