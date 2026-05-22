using System;

namespace System.Xml.Schema
{
	// Token: 0x020001B4 RID: 436
	internal sealed class BitSet
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x00002117 File Offset: 0x00000317
		private BitSet()
		{
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x000834F8 File Offset: 0x000816F8
		public BitSet(int count)
		{
			this.count = count;
			this.bits = new uint[this.Subscript(count + 31)];
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x0008351C File Offset: 0x0008171C
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000583 RID: 1411
		public bool this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00083530 File Offset: 0x00081730
		public void Clear()
		{
			int num = this.bits.Length;
			while (num-- > 0)
			{
				this.bits[num] = 0U;
			}
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0008355C File Offset: 0x0008175C
		public void Set(int index)
		{
			int num = this.Subscript(index);
			this.EnsureLength(num + 1);
			this.bits[num] |= 1U << index;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00083594 File Offset: 0x00081794
		public bool Get(int index)
		{
			bool flag = false;
			if (index < this.count)
			{
				int num = this.Subscript(index);
				flag = ((ulong)this.bits[num] & (ulong)(1L << (index & 31 & 31))) > 0UL;
			}
			return flag;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000835D0 File Offset: 0x000817D0
		public int NextSet(int startFrom)
		{
			int num = startFrom + 1;
			if (num == this.count)
			{
				return -1;
			}
			int num2 = this.Subscript(num);
			num &= 31;
			uint num3;
			for (num3 = this.bits[num2] >> num; num3 == 0U; num3 = this.bits[num2])
			{
				if (++num2 == this.bits.Length)
				{
					return -1;
				}
				num = 0;
			}
			while ((num3 & 1U) == 0U)
			{
				num3 >>= 1;
				num++;
			}
			return (num2 << 5) + num;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x0008363C File Offset: 0x0008183C
		public void And(BitSet other)
		{
			if (this == other)
			{
				return;
			}
			int num = this.bits.Length;
			int num2 = other.bits.Length;
			int i = ((num > num2) ? num2 : num);
			int num3 = i;
			while (num3-- > 0)
			{
				this.bits[num3] &= other.bits[num3];
			}
			while (i < num)
			{
				this.bits[i] = 0U;
				i++;
			}
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000836A0 File Offset: 0x000818A0
		public void Or(BitSet other)
		{
			if (this == other)
			{
				return;
			}
			int num = other.bits.Length;
			this.EnsureLength(num);
			int num2 = num;
			while (num2-- > 0)
			{
				this.bits[num2] |= other.bits[num2];
			}
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x000836E8 File Offset: 0x000818E8
		public override int GetHashCode()
		{
			int num = 1234;
			int num2 = this.bits.Length;
			while (--num2 >= 0)
			{
				num ^= (int)(this.bits[num2] * (uint)(num2 + 1));
			}
			return num ^ num;
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00083720 File Offset: 0x00081920
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			BitSet bitSet = (BitSet)obj;
			int num = this.bits.Length;
			int num2 = bitSet.bits.Length;
			int num3 = ((num > num2) ? num2 : num);
			int num4 = num3;
			while (num4-- > 0)
			{
				if (this.bits[num4] != bitSet.bits[num4])
				{
					return false;
				}
			}
			if (num > num3)
			{
				int num5 = num;
				while (num5-- > num3)
				{
					if (this.bits[num5] != 0U)
					{
						return false;
					}
				}
			}
			else
			{
				int num6 = num2;
				while (num6-- > num3)
				{
					if (bitSet.bits[num6] != 0U)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000837C1 File Offset: 0x000819C1
		public BitSet Clone()
		{
			return new BitSet
			{
				count = this.count,
				bits = (uint[])this.bits.Clone()
			};
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x000837EC File Offset: 0x000819EC
		public bool IsEmpty
		{
			get
			{
				uint num = 0U;
				for (int i = 0; i < this.bits.Length; i++)
				{
					num |= this.bits[i];
				}
				return num == 0U;
			}
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x00083820 File Offset: 0x00081A20
		public bool Intersects(BitSet other)
		{
			int num = Math.Min(this.bits.Length, other.bits.Length);
			while (--num >= 0)
			{
				if ((this.bits[num] & other.bits[num]) != 0U)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x00083863 File Offset: 0x00081A63
		private int Subscript(int bitIndex)
		{
			return bitIndex >> 5;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00083868 File Offset: 0x00081A68
		private void EnsureLength(int nRequiredLength)
		{
			if (nRequiredLength > this.bits.Length)
			{
				int num = 2 * this.bits.Length;
				if (num < nRequiredLength)
				{
					num = nRequiredLength;
				}
				uint[] array = new uint[num];
				Array.Copy(this.bits, array, this.bits.Length);
				this.bits = array;
			}
		}

		// Token: 0x040008CE RID: 2254
		private int count;

		// Token: 0x040008CF RID: 2255
		private uint[] bits;
	}
}
