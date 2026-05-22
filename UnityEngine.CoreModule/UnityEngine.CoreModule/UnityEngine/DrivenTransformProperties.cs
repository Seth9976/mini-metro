using System;

namespace UnityEngine
{
	// Token: 0x02000151 RID: 337
	[Flags]
	public enum DrivenTransformProperties
	{
		// Token: 0x04000527 RID: 1319
		None = 0,
		// Token: 0x04000528 RID: 1320
		All = -1,
		// Token: 0x04000529 RID: 1321
		AnchoredPositionX = 2,
		// Token: 0x0400052A RID: 1322
		AnchoredPositionY = 4,
		// Token: 0x0400052B RID: 1323
		AnchoredPositionZ = 8,
		// Token: 0x0400052C RID: 1324
		Rotation = 16,
		// Token: 0x0400052D RID: 1325
		ScaleX = 32,
		// Token: 0x0400052E RID: 1326
		ScaleY = 64,
		// Token: 0x0400052F RID: 1327
		ScaleZ = 128,
		// Token: 0x04000530 RID: 1328
		AnchorMinX = 256,
		// Token: 0x04000531 RID: 1329
		AnchorMinY = 512,
		// Token: 0x04000532 RID: 1330
		AnchorMaxX = 1024,
		// Token: 0x04000533 RID: 1331
		AnchorMaxY = 2048,
		// Token: 0x04000534 RID: 1332
		SizeDeltaX = 4096,
		// Token: 0x04000535 RID: 1333
		SizeDeltaY = 8192,
		// Token: 0x04000536 RID: 1334
		PivotX = 16384,
		// Token: 0x04000537 RID: 1335
		PivotY = 32768,
		// Token: 0x04000538 RID: 1336
		AnchoredPosition = 6,
		// Token: 0x04000539 RID: 1337
		AnchoredPosition3D = 14,
		// Token: 0x0400053A RID: 1338
		Scale = 224,
		// Token: 0x0400053B RID: 1339
		AnchorMin = 768,
		// Token: 0x0400053C RID: 1340
		AnchorMax = 3072,
		// Token: 0x0400053D RID: 1341
		Anchors = 3840,
		// Token: 0x0400053E RID: 1342
		SizeDelta = 12288,
		// Token: 0x0400053F RID: 1343
		Pivot = 49152
	}
}
