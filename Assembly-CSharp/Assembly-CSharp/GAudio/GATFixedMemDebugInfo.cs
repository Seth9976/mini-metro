using System;

namespace GAudio
{
	// Token: 0x02000400 RID: 1024
	public class GATFixedMemDebugInfo
	{
		// Token: 0x060029A0 RID: 10656 RVA: 0x000FD721 File Offset: 0x000FB921
		public GATFixedMemDebugInfo(int nb, int allocated, string description)
		{
			this.ChunkNb = nb;
			this.AllocatedSize = allocated;
			this.Description = description;
		}

		// Token: 0x04001CA4 RID: 7332
		public readonly int ChunkNb;

		// Token: 0x04001CA5 RID: 7333
		public readonly int AllocatedSize;

		// Token: 0x04001CA6 RID: 7334
		public readonly string Description;
	}
}
