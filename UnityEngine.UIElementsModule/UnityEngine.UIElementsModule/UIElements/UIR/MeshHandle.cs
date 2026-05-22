using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003AB RID: 939
	internal class MeshHandle : LinkedPoolItem<MeshHandle>
	{
		// Token: 0x04000CC0 RID: 3264
		internal Alloc allocVerts;

		// Token: 0x04000CC1 RID: 3265
		internal Alloc allocIndices;

		// Token: 0x04000CC2 RID: 3266
		internal uint triangleCount;

		// Token: 0x04000CC3 RID: 3267
		internal Page allocPage;

		// Token: 0x04000CC4 RID: 3268
		internal uint allocTime;

		// Token: 0x04000CC5 RID: 3269
		internal uint updateAllocID;
	}
}
