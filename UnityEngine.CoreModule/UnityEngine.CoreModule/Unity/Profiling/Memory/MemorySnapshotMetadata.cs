using System;

namespace Unity.Profiling.Memory
{
	// Token: 0x0200002B RID: 43
	public class MemorySnapshotMetadata
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000026D6 File Offset: 0x000008D6
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026DE File Offset: 0x000008DE
		public string Description { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026E7 File Offset: 0x000008E7
		internal byte[] Data { get; }
	}
}
