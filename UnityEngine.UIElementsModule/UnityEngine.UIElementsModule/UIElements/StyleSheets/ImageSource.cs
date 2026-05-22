using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000406 RID: 1030
	internal struct ImageSource
	{
		// Token: 0x06001B68 RID: 7016 RVA: 0x0007FA34 File Offset: 0x0007DC34
		public bool IsNull()
		{
			return this.texture == null && this.sprite == null && this.vectorImage == null && this.renderTexture == null;
		}

		// Token: 0x04000F95 RID: 3989
		public Texture2D texture;

		// Token: 0x04000F96 RID: 3990
		public Sprite sprite;

		// Token: 0x04000F97 RID: 3991
		public VectorImage vectorImage;

		// Token: 0x04000F98 RID: 3992
		public RenderTexture renderTexture;
	}
}
