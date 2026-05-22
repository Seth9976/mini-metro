using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003B4 RID: 948
	internal class BestFitAllocator
	{
		// Token: 0x0600194E RID: 6478 RVA: 0x0006C204 File Offset: 0x0006A404
		public BestFitAllocator(uint size)
		{
			this.totalSize = size;
			this.m_FirstBlock = (this.m_FirstAvailableBlock = this.m_BlockPool.Get());
			this.m_FirstAvailableBlock.end = size;
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0006C251 File Offset: 0x0006A451
		public uint totalSize { get; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0006C25C File Offset: 0x0006A45C
		public uint highWatermark
		{
			get
			{
				return this.m_HighWatermark;
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0006C274 File Offset: 0x0006A474
		public Alloc Allocate(uint size)
		{
			BestFitAllocator.Block block = this.BestFitFindAvailableBlock(size);
			bool flag = block == null;
			Alloc alloc;
			if (flag)
			{
				alloc = default(Alloc);
			}
			else
			{
				Debug.Assert(block.size >= size);
				Debug.Assert(!block.allocated);
				bool flag2 = size != block.size;
				if (flag2)
				{
					this.SplitBlock(block, size);
				}
				Debug.Assert(block.size == size);
				bool flag3 = block.end > this.m_HighWatermark;
				if (flag3)
				{
					this.m_HighWatermark = block.end;
				}
				bool flag4 = block == this.m_FirstAvailableBlock;
				if (flag4)
				{
					this.m_FirstAvailableBlock = this.m_FirstAvailableBlock.nextAvailable;
				}
				bool flag5 = block.prevAvailable != null;
				if (flag5)
				{
					block.prevAvailable.nextAvailable = block.nextAvailable;
				}
				bool flag6 = block.nextAvailable != null;
				if (flag6)
				{
					block.nextAvailable.prevAvailable = block.prevAvailable;
				}
				block.allocated = true;
				block.prevAvailable = (block.nextAvailable = null);
				alloc = new Alloc
				{
					start = block.start,
					size = block.size,
					handle = block
				};
			}
			return alloc;
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0006C3B4 File Offset: 0x0006A5B4
		public void Free(Alloc alloc)
		{
			BestFitAllocator.Block block = (BestFitAllocator.Block)alloc.handle;
			bool flag = !block.allocated;
			if (flag)
			{
				Debug.Assert(false, "Severe error: UIR allocation double-free");
			}
			else
			{
				Debug.Assert(block.allocated);
				Debug.Assert(block.start == alloc.start);
				Debug.Assert(block.size == alloc.size);
				bool flag2 = block.end == this.m_HighWatermark;
				if (flag2)
				{
					bool flag3 = block.prev != null;
					if (flag3)
					{
						this.m_HighWatermark = (block.prev.allocated ? block.prev.end : block.prev.start);
					}
					else
					{
						this.m_HighWatermark = 0U;
					}
				}
				block.allocated = false;
				BestFitAllocator.Block block2 = this.m_FirstAvailableBlock;
				BestFitAllocator.Block block3 = null;
				while (block2 != null && block2.start < block.start)
				{
					block3 = block2;
					block2 = block2.nextAvailable;
				}
				bool flag4 = block3 == null;
				if (flag4)
				{
					Debug.Assert(block.prevAvailable == null);
					block.nextAvailable = this.m_FirstAvailableBlock;
					this.m_FirstAvailableBlock = block;
				}
				else
				{
					block.prevAvailable = block3;
					block.nextAvailable = block3.nextAvailable;
					block3.nextAvailable = block;
				}
				bool flag5 = block.nextAvailable != null;
				if (flag5)
				{
					block.nextAvailable.prevAvailable = block;
				}
				bool flag6 = block.prevAvailable == block.prev && block.prev != null;
				if (flag6)
				{
					block = this.CoalesceBlockWithPrevious(block);
				}
				bool flag7 = block.nextAvailable == block.next && block.next != null;
				if (flag7)
				{
					block = this.CoalesceBlockWithPrevious(block.next);
				}
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0006C570 File Offset: 0x0006A770
		private BestFitAllocator.Block CoalesceBlockWithPrevious(BestFitAllocator.Block block)
		{
			Debug.Assert(block.prevAvailable.end == block.start);
			Debug.Assert(block.prev.nextAvailable == block);
			BestFitAllocator.Block prev = block.prev;
			prev.next = block.next;
			bool flag = block.next != null;
			if (flag)
			{
				block.next.prev = prev;
			}
			prev.nextAvailable = block.nextAvailable;
			bool flag2 = block.nextAvailable != null;
			if (flag2)
			{
				block.nextAvailable.prevAvailable = block.prevAvailable;
			}
			prev.end = block.end;
			this.m_BlockPool.Return(block);
			return prev;
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0006C620 File Offset: 0x0006A820
		private BestFitAllocator.Block BestFitFindAvailableBlock(uint size)
		{
			BestFitAllocator.Block block = this.m_FirstAvailableBlock;
			BestFitAllocator.Block block2 = null;
			uint num = uint.MaxValue;
			while (block != null)
			{
				bool flag = block.size >= size && num > block.size;
				if (flag)
				{
					block2 = block;
					num = block.size;
				}
				block = block.nextAvailable;
			}
			return block2;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0006C67C File Offset: 0x0006A87C
		private void SplitBlock(BestFitAllocator.Block block, uint size)
		{
			Debug.Assert(block.size > size);
			BestFitAllocator.Block block2 = this.m_BlockPool.Get();
			block2.next = block.next;
			block2.nextAvailable = block.nextAvailable;
			block2.prev = block;
			block2.prevAvailable = block;
			block2.start = block.start + size;
			block2.end = block.end;
			bool flag = block2.next != null;
			if (flag)
			{
				block2.next.prev = block2;
			}
			bool flag2 = block2.nextAvailable != null;
			if (flag2)
			{
				block2.nextAvailable.prevAvailable = block2;
			}
			block.next = block2;
			block.nextAvailable = block2;
			block.end = block2.start;
		}

		// Token: 0x04000D10 RID: 3344
		private BestFitAllocator.Block m_FirstBlock;

		// Token: 0x04000D11 RID: 3345
		private BestFitAllocator.Block m_FirstAvailableBlock;

		// Token: 0x04000D12 RID: 3346
		private BestFitAllocator.BlockPool m_BlockPool = new BestFitAllocator.BlockPool();

		// Token: 0x04000D13 RID: 3347
		private uint m_HighWatermark;

		// Token: 0x020003B5 RID: 949
		private class BlockPool : LinkedPool<BestFitAllocator.Block>
		{
			// Token: 0x06001956 RID: 6486 RVA: 0x0006C734 File Offset: 0x0006A934
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static BestFitAllocator.Block CreateBlock()
			{
				return new BestFitAllocator.Block();
			}

			// Token: 0x06001957 RID: 6487 RVA: 0x00002F4A File Offset: 0x0000114A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static void ResetBlock(BestFitAllocator.Block block)
			{
			}

			// Token: 0x06001958 RID: 6488 RVA: 0x0006C74B File Offset: 0x0006A94B
			public BlockPool()
				: base(new Func<BestFitAllocator.Block>(BestFitAllocator.BlockPool.CreateBlock), new Action<BestFitAllocator.Block>(BestFitAllocator.BlockPool.ResetBlock), 10000)
			{
			}
		}

		// Token: 0x020003B6 RID: 950
		private class Block : LinkedPoolItem<BestFitAllocator.Block>
		{
			// Token: 0x170005DA RID: 1498
			// (get) Token: 0x06001959 RID: 6489 RVA: 0x0006C774 File Offset: 0x0006A974
			public uint size
			{
				get
				{
					return this.end - this.start;
				}
			}

			// Token: 0x04000D14 RID: 3348
			public uint start;

			// Token: 0x04000D15 RID: 3349
			public uint end;

			// Token: 0x04000D16 RID: 3350
			public BestFitAllocator.Block prev;

			// Token: 0x04000D17 RID: 3351
			public BestFitAllocator.Block next;

			// Token: 0x04000D18 RID: 3352
			public BestFitAllocator.Block prevAvailable;

			// Token: 0x04000D19 RID: 3353
			public BestFitAllocator.Block nextAvailable;

			// Token: 0x04000D1A RID: 3354
			public bool allocated;
		}
	}
}
