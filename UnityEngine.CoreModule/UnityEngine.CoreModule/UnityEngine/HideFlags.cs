using System;

namespace UnityEngine
{
	// Token: 0x02000137 RID: 311
	[Flags]
	public enum HideFlags
	{
		// Token: 0x040004E5 RID: 1253
		None = 0,
		// Token: 0x040004E6 RID: 1254
		HideInHierarchy = 1,
		// Token: 0x040004E7 RID: 1255
		HideInInspector = 2,
		// Token: 0x040004E8 RID: 1256
		DontSaveInEditor = 4,
		// Token: 0x040004E9 RID: 1257
		NotEditable = 8,
		// Token: 0x040004EA RID: 1258
		DontSaveInBuild = 16,
		// Token: 0x040004EB RID: 1259
		DontUnloadUnusedAsset = 32,
		// Token: 0x040004EC RID: 1260
		DontSave = 52,
		// Token: 0x040004ED RID: 1261
		HideAndDontSave = 61
	}
}
