using System;

namespace GAudio
{
	// Token: 0x020003FF RID: 1023
	public class GATMemDebugInfo
	{
		// Token: 0x0600299E RID: 10654 RVA: 0x000FD6D7 File Offset: 0x000FB8D7
		public GATMemDebugInfo(int nb, int allocated, int max)
		{
			this.ChunkNb = nb;
			this.AllocatedSize = allocated;
			this.MaxSize = max;
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000FD6F4 File Offset: 0x000FB8F4
		public string Description()
		{
			return string.Format("Chunk {0}, allocated: {1}, max: {2}", this.ChunkNb, this.AllocatedSize, this.MaxSize);
		}

		// Token: 0x04001CA1 RID: 7329
		public readonly int ChunkNb;

		// Token: 0x04001CA2 RID: 7330
		public readonly int AllocatedSize;

		// Token: 0x04001CA3 RID: 7331
		public readonly int MaxSize;
	}
}
