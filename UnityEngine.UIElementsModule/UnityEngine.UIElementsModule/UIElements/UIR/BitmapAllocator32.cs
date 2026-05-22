using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003F1 RID: 1009
	internal struct BitmapAllocator32
	{
		// Token: 0x06001A69 RID: 6761 RVA: 0x00072658 File Offset: 0x00070858
		public void Construct(int pageHeight, int entryWidth = 1, int entryHeight = 1)
		{
			this.m_PageHeight = pageHeight;
			this.m_Pages = new List<BitmapAllocator32.Page>(1);
			this.m_AllocMap = new List<uint>(this.m_PageHeight * this.m_Pages.Capacity);
			this.m_EntryWidth = entryWidth;
			this.m_EntryHeight = entryHeight;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000726A4 File Offset: 0x000708A4
		public void ForceFirstAlloc(ushort firstPageX, ushort firstPageY)
		{
			this.m_AllocMap.Add(4294967294U);
			for (int i = 1; i < this.m_PageHeight; i++)
			{
				this.m_AllocMap.Add(uint.MaxValue);
			}
			this.m_Pages.Add(new BitmapAllocator32.Page
			{
				x = firstPageX,
				y = firstPageY,
				freeSlots = 32 * this.m_PageHeight - 1
			});
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x0007271C File Offset: 0x0007091C
		public BMPAlloc Allocate(BaseShaderInfoStorage storage)
		{
			int count = this.m_Pages.Count;
			for (int i = 0; i < count; i++)
			{
				BitmapAllocator32.Page page = this.m_Pages[i];
				bool flag = page.freeSlots == 0;
				if (!flag)
				{
					int j = i * this.m_PageHeight;
					int num = j + this.m_PageHeight;
					while (j < num)
					{
						uint num2 = this.m_AllocMap[j];
						bool flag2 = num2 == 0U;
						if (!flag2)
						{
							byte b = BitmapAllocator32.CountTrailingZeroes(num2);
							this.m_AllocMap[j] = num2 & ~(1U << (int)b);
							page.freeSlots--;
							this.m_Pages[i] = page;
							return new BMPAlloc
							{
								page = i,
								pageLine = (ushort)(j - i * this.m_PageHeight),
								bitIndex = b,
								ownedState = OwnedState.Owned
							};
						}
						j++;
					}
				}
			}
			RectInt rectInt;
			bool flag3 = storage == null || !storage.AllocateRect(32 * this.m_EntryWidth, this.m_PageHeight * this.m_EntryHeight, out rectInt);
			if (flag3)
			{
				return BMPAlloc.Invalid;
			}
			this.m_AllocMap.Capacity += this.m_PageHeight;
			this.m_AllocMap.Add(4294967294U);
			for (int k = 1; k < this.m_PageHeight; k++)
			{
				this.m_AllocMap.Add(uint.MaxValue);
			}
			this.m_Pages.Add(new BitmapAllocator32.Page
			{
				x = (ushort)rectInt.xMin,
				y = (ushort)rectInt.yMin,
				freeSlots = 32 * this.m_PageHeight - 1
			});
			return new BMPAlloc
			{
				page = this.m_Pages.Count - 1,
				ownedState = OwnedState.Owned
			};
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00072930 File Offset: 0x00070B30
		public void Free(BMPAlloc alloc)
		{
			Debug.Assert(alloc.ownedState == OwnedState.Owned);
			int num = alloc.page * this.m_PageHeight + (int)alloc.pageLine;
			this.m_AllocMap[num] = this.m_AllocMap[num] | (1U << (int)alloc.bitIndex);
			BitmapAllocator32.Page page = this.m_Pages[alloc.page];
			page.freeSlots++;
			this.m_Pages[alloc.page] = page;
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x000729B8 File Offset: 0x00070BB8
		public int entryWidth
		{
			get
			{
				return this.m_EntryWidth;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x000729D0 File Offset: 0x00070BD0
		public int entryHeight
		{
			get
			{
				return this.m_EntryHeight;
			}
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x000729E8 File Offset: 0x00070BE8
		internal void GetAllocPageAtlasLocation(int page, out ushort x, out ushort y)
		{
			BitmapAllocator32.Page page2 = this.m_Pages[page];
			x = page2.x;
			y = page2.y;
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x00072A14 File Offset: 0x00070C14
		private static byte CountTrailingZeroes(uint val)
		{
			byte b = 0;
			bool flag = (val & 65535U) == 0U;
			if (flag)
			{
				val >>= 16;
				b = 16;
			}
			bool flag2 = (val & 255U) == 0U;
			if (flag2)
			{
				val >>= 8;
				b += 8;
			}
			bool flag3 = (val & 15U) == 0U;
			if (flag3)
			{
				val >>= 4;
				b += 4;
			}
			bool flag4 = (val & 3U) == 0U;
			if (flag4)
			{
				val >>= 2;
				b += 2;
			}
			bool flag5 = (val & 1U) == 0U;
			if (flag5)
			{
				b += 1;
			}
			return b;
		}

		// Token: 0x04000EA0 RID: 3744
		private int m_PageHeight;

		// Token: 0x04000EA1 RID: 3745
		private List<BitmapAllocator32.Page> m_Pages;

		// Token: 0x04000EA2 RID: 3746
		private List<uint> m_AllocMap;

		// Token: 0x04000EA3 RID: 3747
		private int m_EntryWidth;

		// Token: 0x04000EA4 RID: 3748
		private int m_EntryHeight;

		// Token: 0x020003F2 RID: 1010
		private struct Page
		{
			// Token: 0x04000EA5 RID: 3749
			public ushort x;

			// Token: 0x04000EA6 RID: 3750
			public ushort y;

			// Token: 0x04000EA7 RID: 3751
			public int freeSlots;
		}
	}
}
