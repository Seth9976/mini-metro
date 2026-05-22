using System;

namespace System.Net
{
	// Token: 0x020004BC RID: 1212
	internal class ScatterGatherBuffers
	{
		// Token: 0x06001F3F RID: 7999 RVA: 0x0007C798 File Offset: 0x0007A998
		internal ScatterGatherBuffers()
		{
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x0007C7AB File Offset: 0x0007A9AB
		internal ScatterGatherBuffers(long totalSize)
		{
			if (totalSize > 0L)
			{
				this.currentChunk = this.AllocateMemoryChunk((totalSize > 2147483647L) ? int.MaxValue : ((int)totalSize));
			}
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0007C7E4 File Offset: 0x0007A9E4
		internal BufferOffsetSize[] GetBuffers()
		{
			if (this.Empty)
			{
				return null;
			}
			BufferOffsetSize[] array = new BufferOffsetSize[this.chunkCount];
			int num = 0;
			for (ScatterGatherBuffers.MemoryChunk next = this.headChunk; next != null; next = next.Next)
			{
				array[num] = new BufferOffsetSize(next.Buffer, 0, next.FreeOffset, false);
				num++;
			}
			return array;
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x0007C837 File Offset: 0x0007AA37
		private bool Empty
		{
			get
			{
				return this.headChunk == null || this.chunkCount == 0;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001F43 RID: 8003 RVA: 0x0007C84C File Offset: 0x0007AA4C
		internal int Length
		{
			get
			{
				return this.totalLength;
			}
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x0007C854 File Offset: 0x0007AA54
		internal void Write(byte[] buffer, int offset, int count)
		{
			while (count > 0)
			{
				int num = (this.Empty ? 0 : (this.currentChunk.Buffer.Length - this.currentChunk.FreeOffset));
				if (num == 0)
				{
					ScatterGatherBuffers.MemoryChunk memoryChunk = this.AllocateMemoryChunk(count);
					if (this.currentChunk != null)
					{
						this.currentChunk.Next = memoryChunk;
					}
					this.currentChunk = memoryChunk;
				}
				int num2 = ((count < num) ? count : num);
				Buffer.BlockCopy(buffer, offset, this.currentChunk.Buffer, this.currentChunk.FreeOffset, num2);
				offset += num2;
				count -= num2;
				this.totalLength += num2;
				this.currentChunk.FreeOffset += num2;
			}
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x0007C90C File Offset: 0x0007AB0C
		private ScatterGatherBuffers.MemoryChunk AllocateMemoryChunk(int newSize)
		{
			if (newSize > this.nextChunkLength)
			{
				this.nextChunkLength = newSize;
			}
			ScatterGatherBuffers.MemoryChunk memoryChunk = new ScatterGatherBuffers.MemoryChunk(this.nextChunkLength);
			if (this.Empty)
			{
				this.headChunk = memoryChunk;
			}
			this.nextChunkLength *= 2;
			this.chunkCount++;
			return memoryChunk;
		}

		// Token: 0x040013F2 RID: 5106
		private ScatterGatherBuffers.MemoryChunk headChunk;

		// Token: 0x040013F3 RID: 5107
		private ScatterGatherBuffers.MemoryChunk currentChunk;

		// Token: 0x040013F4 RID: 5108
		private int nextChunkLength = 1024;

		// Token: 0x040013F5 RID: 5109
		private int totalLength;

		// Token: 0x040013F6 RID: 5110
		private int chunkCount;

		// Token: 0x020004BD RID: 1213
		private class MemoryChunk
		{
			// Token: 0x06001F46 RID: 8006 RVA: 0x0007C961 File Offset: 0x0007AB61
			internal MemoryChunk(int bufferSize)
			{
				this.Buffer = new byte[bufferSize];
			}

			// Token: 0x040013F7 RID: 5111
			internal byte[] Buffer;

			// Token: 0x040013F8 RID: 5112
			internal int FreeOffset;

			// Token: 0x040013F9 RID: 5113
			internal ScatterGatherBuffers.MemoryChunk Next;
		}
	}
}
