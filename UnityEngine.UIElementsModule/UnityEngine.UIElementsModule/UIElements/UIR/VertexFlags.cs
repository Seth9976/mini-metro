using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003BA RID: 954
	internal enum VertexFlags
	{
		// Token: 0x04000D2F RID: 3375
		IsSolid,
		// Token: 0x04000D30 RID: 3376
		IsText,
		// Token: 0x04000D31 RID: 3377
		IsTextured,
		// Token: 0x04000D32 RID: 3378
		IsDynamic,
		// Token: 0x04000D33 RID: 3379
		IsSvgGradients,
		// Token: 0x04000D34 RID: 3380
		[Obsolete("Enum member VertexFlags.LastType has been deprecated. Use VertexFlags.IsGraphViewEdge instead.")]
		LastType = 10,
		// Token: 0x04000D35 RID: 3381
		IsGraphViewEdge = 10
	}
}
