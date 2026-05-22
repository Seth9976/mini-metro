using System;

namespace UnityEngine.UI
{
	// Token: 0x0200004D RID: 77
	internal static class Misc
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000F0A6 File Offset: 0x0000D2A6
		public static void DestroyImmediate(Object obj)
		{
			if (obj != null)
			{
				if (Application.isEditor)
				{
					Object.DestroyImmediate(obj);
					return;
				}
				Object.Destroy(obj);
			}
		}
	}
}
