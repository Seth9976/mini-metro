using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000269 RID: 617
	public struct BatchCullingOutputDrawCommands
	{
		// Token: 0x040006CE RID: 1742
		public unsafe BatchDrawCommand* drawCommands;

		// Token: 0x040006CF RID: 1743
		public unsafe int* visibleInstances;

		// Token: 0x040006D0 RID: 1744
		public unsafe BatchDrawRange* drawRanges;

		// Token: 0x040006D1 RID: 1745
		public unsafe float* instanceSortingPositions;

		// Token: 0x040006D2 RID: 1746
		public unsafe int* drawCommandPickingInstanceIDs;

		// Token: 0x040006D3 RID: 1747
		public int drawCommandCount;

		// Token: 0x040006D4 RID: 1748
		public int visibleInstanceCount;

		// Token: 0x040006D5 RID: 1749
		public int drawRangeCount;

		// Token: 0x040006D6 RID: 1750
		public int instanceSortingPositionFloatCount;
	}
}
