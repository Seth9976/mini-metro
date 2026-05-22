using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000133 RID: 307
	internal struct CountingBloomFilter
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x00027BE8 File Offset: 0x00025DE8
		private unsafe void AdjustSlot(uint index, bool increment)
		{
			if (increment)
			{
				bool flag = *((ref this.m_Counters.FixedElementField) + (UIntPtr)index) != byte.MaxValue;
				if (flag)
				{
					ref byte ptr = (ref this.m_Counters.FixedElementField) + (UIntPtr)index;
					ptr += 1;
				}
			}
			else
			{
				bool flag2 = *((ref this.m_Counters.FixedElementField) + (UIntPtr)index) > 0;
				if (flag2)
				{
					ref byte ptr2 = (ref this.m_Counters.FixedElementField) + (UIntPtr)index;
					ptr2 -= 1;
				}
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00027C5C File Offset: 0x00025E5C
		private uint Hash1(uint hash)
		{
			return hash & 16383U;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00027C78 File Offset: 0x00025E78
		private uint Hash2(uint hash)
		{
			return (hash >> 14) & 16383U;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00027C94 File Offset: 0x00025E94
		private unsafe bool IsSlotEmpty(uint index)
		{
			return *((ref this.m_Counters.FixedElementField) + (UIntPtr)index) == 0;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00027CB8 File Offset: 0x00025EB8
		public void InsertHash(uint hash)
		{
			this.AdjustSlot(this.Hash1(hash), true);
			this.AdjustSlot(this.Hash2(hash), true);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00027CD9 File Offset: 0x00025ED9
		public void RemoveHash(uint hash)
		{
			this.AdjustSlot(this.Hash1(hash), false);
			this.AdjustSlot(this.Hash2(hash), false);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00027CFC File Offset: 0x00025EFC
		public bool ContainsHash(uint hash)
		{
			return !this.IsSlotEmpty(this.Hash1(hash)) && !this.IsSlotEmpty(this.Hash2(hash));
		}

		// Token: 0x040004CC RID: 1228
		[FixedBuffer(typeof(byte), 16384)]
		private CountingBloomFilter.<m_Counters>e__FixedBuffer m_Counters;

		// Token: 0x02000134 RID: 308
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(0, Size = 16384)]
		public struct <m_Counters>e__FixedBuffer
		{
			// Token: 0x040004CD RID: 1229
			public byte FixedElementField;
		}
	}
}
