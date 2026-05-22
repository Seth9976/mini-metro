using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000404 RID: 1028
	[Serializable]
	internal struct ScalableImage
	{
		// Token: 0x06001B67 RID: 7015 RVA: 0x0007F9F0 File Offset: 0x0007DBF0
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[] { "normalImage", this.normalImage, "highResolutionImage", this.highResolutionImage });
		}

		// Token: 0x04000F91 RID: 3985
		public Texture2D normalImage;

		// Token: 0x04000F92 RID: 3986
		public Texture2D highResolutionImage;
	}
}
