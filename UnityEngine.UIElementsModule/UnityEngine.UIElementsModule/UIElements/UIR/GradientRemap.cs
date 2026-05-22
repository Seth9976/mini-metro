using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003ED RID: 1005
	internal class GradientRemap : LinkedPoolItem<GradientRemap>
	{
		// Token: 0x06001A59 RID: 6745 RVA: 0x00072130 File Offset: 0x00070330
		public void Reset()
		{
			this.origIndex = 0;
			this.destIndex = 0;
			this.location = default(RectInt);
			this.atlas = TextureId.invalid;
		}

		// Token: 0x04000E89 RID: 3721
		public int origIndex;

		// Token: 0x04000E8A RID: 3722
		public int destIndex;

		// Token: 0x04000E8B RID: 3723
		public RectInt location;

		// Token: 0x04000E8C RID: 3724
		public GradientRemap next;

		// Token: 0x04000E8D RID: 3725
		public TextureId atlas;
	}
}
