using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200024F RID: 591
	[Flags]
	public enum MeshUpdateFlags
	{
		// Token: 0x04000617 RID: 1559
		Default = 0,
		// Token: 0x04000618 RID: 1560
		DontValidateIndices = 1,
		// Token: 0x04000619 RID: 1561
		DontResetBoneBounds = 2,
		// Token: 0x0400061A RID: 1562
		DontNotifyMeshUsers = 4,
		// Token: 0x0400061B RID: 1563
		DontRecalculateBounds = 8
	}
}
