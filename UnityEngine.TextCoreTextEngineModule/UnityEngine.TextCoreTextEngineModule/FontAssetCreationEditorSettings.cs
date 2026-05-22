using System;
using UnityEngine.Internal;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000006 RID: 6
	[ExcludeFromDocs]
	[Serializable]
	public struct FontAssetCreationEditorSettings
	{
		// Token: 0x0400000D RID: 13
		public string sourceFontFileGUID;

		// Token: 0x0400000E RID: 14
		public int faceIndex;

		// Token: 0x0400000F RID: 15
		public int pointSizeSamplingMode;

		// Token: 0x04000010 RID: 16
		public int pointSize;

		// Token: 0x04000011 RID: 17
		public int padding;

		// Token: 0x04000012 RID: 18
		public int paddingMode;

		// Token: 0x04000013 RID: 19
		public int packingMode;

		// Token: 0x04000014 RID: 20
		public int atlasWidth;

		// Token: 0x04000015 RID: 21
		public int atlasHeight;

		// Token: 0x04000016 RID: 22
		public int characterSetSelectionMode;

		// Token: 0x04000017 RID: 23
		public string characterSequence;

		// Token: 0x04000018 RID: 24
		public string referencedFontAssetGUID;

		// Token: 0x04000019 RID: 25
		public string referencedTextAssetGUID;

		// Token: 0x0400001A RID: 26
		public int fontStyle;

		// Token: 0x0400001B RID: 27
		public float fontStyleModifier;

		// Token: 0x0400001C RID: 28
		public int renderMode;

		// Token: 0x0400001D RID: 29
		public bool includeFontFeatures;
	}
}
