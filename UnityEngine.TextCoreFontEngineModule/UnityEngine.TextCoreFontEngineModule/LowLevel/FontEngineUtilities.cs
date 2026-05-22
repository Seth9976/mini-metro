using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x0200000D RID: 13
	internal struct FontEngineUtilities
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002C68 File Offset: 0x00000E68
		internal static int MaxValue(int a, int b, int c)
		{
			return (a < b) ? ((b < c) ? c : b) : ((a < c) ? c : a);
		}
	}
}
