using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000372 RID: 882
	[Flags]
	internal enum VisualElementFlags
	{
		// Token: 0x04000BF4 RID: 3060
		WorldTransformDirty = 1,
		// Token: 0x04000BF5 RID: 3061
		WorldTransformInverseDirty = 2,
		// Token: 0x04000BF6 RID: 3062
		WorldClipDirty = 4,
		// Token: 0x04000BF7 RID: 3063
		BoundingBoxDirty = 8,
		// Token: 0x04000BF8 RID: 3064
		WorldBoundingBoxDirty = 16,
		// Token: 0x04000BF9 RID: 3065
		EventCallbackParentCategoriesDirty = 32,
		// Token: 0x04000BFA RID: 3066
		LayoutManual = 64,
		// Token: 0x04000BFB RID: 3067
		CompositeRoot = 128,
		// Token: 0x04000BFC RID: 3068
		RequireMeasureFunction = 256,
		// Token: 0x04000BFD RID: 3069
		EnableViewDataPersistence = 512,
		// Token: 0x04000BFE RID: 3070
		DisableClipping = 1024,
		// Token: 0x04000BFF RID: 3071
		NeedsAttachToPanelEvent = 2048,
		// Token: 0x04000C00 RID: 3072
		HierarchyDisplayed = 4096,
		// Token: 0x04000C01 RID: 3073
		StyleInitialized = 8192,
		// Token: 0x04000C02 RID: 3074
		Init = 4159
	}
}
