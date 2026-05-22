using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000261 RID: 609
	[Flags]
	public enum BatchDrawCommandFlags
	{
		// Token: 0x040006A7 RID: 1703
		None = 0,
		// Token: 0x040006A8 RID: 1704
		FlipWinding = 1,
		// Token: 0x040006A9 RID: 1705
		HasMotion = 2,
		// Token: 0x040006AA RID: 1706
		IsLightMapped = 4,
		// Token: 0x040006AB RID: 1707
		HasSortingPosition = 8,
		// Token: 0x040006AC RID: 1708
		LODCrossFade = 16
	}
}
