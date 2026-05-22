using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003BC RID: 956
	internal enum CommandType
	{
		// Token: 0x04000D3B RID: 3387
		Draw,
		// Token: 0x04000D3C RID: 3388
		ImmediateCull,
		// Token: 0x04000D3D RID: 3389
		Immediate,
		// Token: 0x04000D3E RID: 3390
		PushView,
		// Token: 0x04000D3F RID: 3391
		PopView,
		// Token: 0x04000D40 RID: 3392
		PushScissor,
		// Token: 0x04000D41 RID: 3393
		PopScissor,
		// Token: 0x04000D42 RID: 3394
		PushRenderTexture,
		// Token: 0x04000D43 RID: 3395
		PopRenderTexture,
		// Token: 0x04000D44 RID: 3396
		BlitToPreviousRT,
		// Token: 0x04000D45 RID: 3397
		PushDefaultMaterial,
		// Token: 0x04000D46 RID: 3398
		PopDefaultMaterial
	}
}
