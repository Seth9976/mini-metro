using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003EA RID: 1002
	internal class VectorImageRenderInfo : LinkedPoolItem<VectorImageRenderInfo>
	{
		// Token: 0x06001A52 RID: 6738 RVA: 0x00072094 File Offset: 0x00070294
		public void Reset()
		{
			this.useCount = 0;
			this.firstGradientRemap = null;
			this.gradientSettingsAlloc = default(Alloc);
		}

		// Token: 0x04000E83 RID: 3715
		public int useCount;

		// Token: 0x04000E84 RID: 3716
		public GradientRemap firstGradientRemap;

		// Token: 0x04000E85 RID: 3717
		public Alloc gradientSettingsAlloc;
	}
}
