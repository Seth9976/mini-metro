using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003B7 RID: 951
	internal class GPUBufferAllocator
	{
		// Token: 0x0600195B RID: 6491 RVA: 0x0006C79C File Offset: 0x0006A99C
		public GPUBufferAllocator(uint maxSize)
		{
			this.m_Low = new BestFitAllocator(maxSize);
			this.m_High = new BestFitAllocator(maxSize);
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0006C7C0 File Offset: 0x0006A9C0
		public Alloc Allocate(uint size, bool shortLived)
		{
			bool flag = !shortLived;
			Alloc alloc;
			if (flag)
			{
				alloc = this.m_Low.Allocate(size);
			}
			else
			{
				alloc = this.m_High.Allocate(size);
				alloc.start = this.m_High.totalSize - alloc.start - alloc.size;
			}
			alloc.shortLived = shortLived;
			bool flag2 = this.HighLowCollide() && alloc.size > 0U;
			Alloc alloc2;
			if (flag2)
			{
				this.Free(alloc);
				alloc2 = default(Alloc);
			}
			else
			{
				alloc2 = alloc;
			}
			return alloc2;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0006C854 File Offset: 0x0006AA54
		public void Free(Alloc alloc)
		{
			bool flag = !alloc.shortLived;
			if (flag)
			{
				this.m_Low.Free(alloc);
			}
			else
			{
				alloc.start = this.m_High.totalSize - alloc.start - alloc.size;
				this.m_High.Free(alloc);
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x0006C8B0 File Offset: 0x0006AAB0
		public bool isEmpty
		{
			get
			{
				return this.m_Low.highWatermark == 0U && this.m_High.highWatermark == 0U;
			}
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0006C8E0 File Offset: 0x0006AAE0
		private bool HighLowCollide()
		{
			return this.m_Low.highWatermark + this.m_High.highWatermark > this.m_Low.totalSize;
		}

		// Token: 0x04000D1B RID: 3355
		private BestFitAllocator m_Low;

		// Token: 0x04000D1C RID: 3356
		private BestFitAllocator m_High;
	}
}
