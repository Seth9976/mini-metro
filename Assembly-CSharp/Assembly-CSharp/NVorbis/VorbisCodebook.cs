using System;
using System.Collections.Generic;
using System.Linq;

namespace NVorbis
{
	// Token: 0x020004A2 RID: 1186
	internal class VorbisCodebook
	{
		// Token: 0x06002F12 RID: 12050 RVA: 0x0010DE6B File Offset: 0x0010C06B
		internal static VorbisCodebook Init(VorbisStreamDecoder vorbis, DataPacket packet, int number)
		{
			VorbisCodebook vorbisCodebook = new VorbisCodebook();
			vorbisCodebook.BookNum = number;
			vorbisCodebook.Init(packet);
			return vorbisCodebook;
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000020F2 File Offset: 0x000002F2
		private VorbisCodebook()
		{
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x0010DE80 File Offset: 0x0010C080
		internal void Init(DataPacket packet)
		{
			if (packet.ReadBits(24) != 5653314UL)
			{
				throw new InvalidDataException();
			}
			this.Dimensions = (int)packet.ReadBits(16);
			this.Entries = (int)packet.ReadBits(24);
			this.Lengths = new int[this.Entries];
			this.InitTree(packet);
			this.InitLookupTable(packet);
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x0010DEE0 File Offset: 0x0010C0E0
		private void InitTree(DataPacket packet)
		{
			int num = 0;
			bool flag;
			if (packet.ReadBit())
			{
				int num2 = (int)packet.ReadBits(5) + 1;
				int i = 0;
				while (i < this.Entries)
				{
					int num3 = (int)packet.ReadBits(Utils.ilog(this.Entries - i));
					while (--num3 >= 0)
					{
						this.Lengths[i++] = num2;
					}
					num2++;
				}
				num = 0;
				flag = false;
			}
			else
			{
				flag = packet.ReadBit();
				for (int j = 0; j < this.Entries; j++)
				{
					if (!flag || packet.ReadBit())
					{
						this.Lengths[j] = (int)packet.ReadBits(5) + 1;
						num++;
					}
					else
					{
						this.Lengths[j] = -1;
					}
				}
			}
			this.MaxBits = this.Lengths.Max();
			int[] array = null;
			if (flag && num >= this.Entries >> 2)
			{
				array = new int[this.Entries];
				Array.Copy(this.Lengths, array, this.Entries);
				flag = false;
			}
			int num4;
			if (flag)
			{
				num4 = num;
			}
			else
			{
				num4 = 0;
			}
			int num5 = num4;
			int[] array2 = null;
			int[] array3 = null;
			if (!flag)
			{
				array3 = new int[this.Entries];
			}
			else if (num5 != 0)
			{
				array = new int[num5];
				array3 = new int[num5];
				array2 = new int[num5];
			}
			if (!this.ComputeCodewords(flag, num5, array3, array, this.Lengths, this.Entries, array2))
			{
				throw new InvalidDataException();
			}
			this.PrefixList = Huffman.BuildPrefixedLinkedList(array2 ?? Enumerable.Range(0, array3.Length).ToArray<int>(), array ?? this.Lengths, array3, out this.PrefixBitLength, out this.PrefixOverflowTree);
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x0010E07C File Offset: 0x0010C27C
		private bool ComputeCodewords(bool sparse, int sortedEntries, int[] codewords, int[] codewordLengths, int[] len, int n, int[] values)
		{
			int num = 0;
			uint[] array = new uint[32];
			int num2 = 0;
			while (num2 < n && len[num2] <= 0)
			{
				num2++;
			}
			if (num2 == n)
			{
				return true;
			}
			this.AddEntry(sparse, codewords, codewordLengths, 0U, num2, num++, len[num2], values);
			for (int i = 1; i <= len[num2]; i++)
			{
				array[i] = 1U << 32 - i;
			}
			for (int i = num2 + 1; i < n; i++)
			{
				int num3 = len[i];
				if (num3 > 0)
				{
					while (num3 > 0 && array[num3] == 0U)
					{
						num3--;
					}
					if (num3 == 0)
					{
						return false;
					}
					uint num4 = array[num3];
					array[num3] = 0U;
					this.AddEntry(sparse, codewords, codewordLengths, Utils.BitReverse(num4), i, num++, len[i], values);
					if (num3 != len[i])
					{
						for (int j = len[i]; j > num3; j--)
						{
							array[j] = num4 + (1U << 32 - j);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x0010E16C File Offset: 0x0010C36C
		private void AddEntry(bool sparse, int[] codewords, int[] codewordLengths, uint huffCode, int symbol, int count, int len, int[] values)
		{
			if (sparse)
			{
				codewords[count] = (int)huffCode;
				codewordLengths[count] = len;
				values[count] = symbol;
				return;
			}
			codewords[symbol] = (int)huffCode;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x0010E18C File Offset: 0x0010C38C
		private void InitLookupTable(DataPacket packet)
		{
			this.MapType = (int)packet.ReadBits(4);
			if (this.MapType == 0)
			{
				return;
			}
			float num = Utils.ConvertFromVorbisFloat32(packet.ReadUInt32());
			float num2 = Utils.ConvertFromVorbisFloat32(packet.ReadUInt32());
			int num3 = (int)packet.ReadBits(4) + 1;
			bool flag = packet.ReadBit();
			int num4 = this.Entries * this.Dimensions;
			float[] array = new float[num4];
			if (this.MapType == 1)
			{
				num4 = this.lookup1_values();
			}
			uint[] array2 = new uint[num4];
			for (int i = 0; i < num4; i++)
			{
				array2[i] = (uint)packet.ReadBits(num3);
			}
			if (this.MapType == 1)
			{
				for (int j = 0; j < this.Entries; j++)
				{
					double num5 = 0.0;
					int num6 = 1;
					for (int k = 0; k < this.Dimensions; k++)
					{
						int num7 = j / num6 % num4;
						double num8 = (double)(array2[num7] * num2 + num) + num5;
						array[j * this.Dimensions + k] = (float)num8;
						if (flag)
						{
							num5 = num8;
						}
						num6 *= num4;
					}
				}
			}
			else
			{
				for (int l = 0; l < this.Entries; l++)
				{
					double num9 = 0.0;
					int num10 = l * this.Dimensions;
					for (int m = 0; m < this.Dimensions; m++)
					{
						double num11 = (double)(array2[num10] * num2 + num) + num9;
						array[l * this.Dimensions + m] = (float)num11;
						if (flag)
						{
							num9 = num11;
						}
						num10++;
					}
				}
			}
			this.LookupTable = array;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x0010E320 File Offset: 0x0010C520
		private int lookup1_values()
		{
			int num = (int)Math.Floor(Math.Exp(Math.Log((double)this.Entries) / (double)this.Dimensions));
			if (Math.Floor(Math.Pow((double)(num + 1), (double)this.Dimensions)) <= (double)this.Entries)
			{
				num++;
			}
			return num;
		}

		// Token: 0x17000B83 RID: 2947
		internal float this[int entry, int dim]
		{
			get
			{
				return this.LookupTable[entry * this.Dimensions + dim];
			}
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x0010E384 File Offset: 0x0010C584
		internal int DecodeScalar(DataPacket packet)
		{
			int num2;
			int num = (int)packet.TryPeekBits(this.PrefixBitLength, out num2);
			if (num2 == 0)
			{
				return -1;
			}
			HuffmanListNode huffmanListNode = this.PrefixList[num];
			if (huffmanListNode != null)
			{
				packet.SkipBits(huffmanListNode.Length);
				return huffmanListNode.Value;
			}
			num = (int)packet.TryPeekBits(this.MaxBits, out num2);
			huffmanListNode = this.PrefixOverflowTree;
			while (huffmanListNode.Bits != (num & huffmanListNode.Mask))
			{
				if ((huffmanListNode = huffmanListNode.Next) == null)
				{
					return -1;
				}
			}
			packet.SkipBits(huffmanListNode.Length);
			return huffmanListNode.Value;
		}

		// Token: 0x04001F17 RID: 7959
		internal int BookNum;

		// Token: 0x04001F18 RID: 7960
		internal int Dimensions;

		// Token: 0x04001F19 RID: 7961
		internal int Entries;

		// Token: 0x04001F1A RID: 7962
		private int[] Lengths;

		// Token: 0x04001F1B RID: 7963
		private float[] LookupTable;

		// Token: 0x04001F1C RID: 7964
		internal int MapType;

		// Token: 0x04001F1D RID: 7965
		private HuffmanListNode PrefixOverflowTree;

		// Token: 0x04001F1E RID: 7966
		private List<HuffmanListNode> PrefixList;

		// Token: 0x04001F1F RID: 7967
		private int PrefixBitLength;

		// Token: 0x04001F20 RID: 7968
		private int MaxBits;
	}
}
