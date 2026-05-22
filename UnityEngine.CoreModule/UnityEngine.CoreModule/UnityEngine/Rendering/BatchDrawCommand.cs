using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000266 RID: 614
	public struct BatchDrawCommand
	{
		// Token: 0x040006BB RID: 1723
		public uint visibleOffset;

		// Token: 0x040006BC RID: 1724
		public uint visibleCount;

		// Token: 0x040006BD RID: 1725
		public BatchID batchID;

		// Token: 0x040006BE RID: 1726
		public BatchMaterialID materialID;

		// Token: 0x040006BF RID: 1727
		public BatchMeshID meshID;

		// Token: 0x040006C0 RID: 1728
		public ushort submeshIndex;

		// Token: 0x040006C1 RID: 1729
		public ushort splitVisibilityMask;

		// Token: 0x040006C2 RID: 1730
		public BatchDrawCommandFlags flags;

		// Token: 0x040006C3 RID: 1731
		public int sortingPosition;
	}
}
