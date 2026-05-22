using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000A2 RID: 162
	[VisibleToOtherModules(new string[] { "UnityEngine.IMGUIModule" })]
	internal struct Internal_DrawTextureArguments
	{
		// Token: 0x040001CF RID: 463
		public Rect screenRect;

		// Token: 0x040001D0 RID: 464
		public Rect sourceRect;

		// Token: 0x040001D1 RID: 465
		public int leftBorder;

		// Token: 0x040001D2 RID: 466
		public int rightBorder;

		// Token: 0x040001D3 RID: 467
		public int topBorder;

		// Token: 0x040001D4 RID: 468
		public int bottomBorder;

		// Token: 0x040001D5 RID: 469
		public Color leftBorderColor;

		// Token: 0x040001D6 RID: 470
		public Color rightBorderColor;

		// Token: 0x040001D7 RID: 471
		public Color topBorderColor;

		// Token: 0x040001D8 RID: 472
		public Color bottomBorderColor;

		// Token: 0x040001D9 RID: 473
		public Color color;

		// Token: 0x040001DA RID: 474
		public Vector4 borderWidths;

		// Token: 0x040001DB RID: 475
		public Vector4 cornerRadiuses;

		// Token: 0x040001DC RID: 476
		public bool smoothCorners;

		// Token: 0x040001DD RID: 477
		public int pass;

		// Token: 0x040001DE RID: 478
		public Texture texture;

		// Token: 0x040001DF RID: 479
		public Material mat;
	}
}
