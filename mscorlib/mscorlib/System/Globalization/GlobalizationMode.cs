using System;

namespace System.Globalization
{
	// Token: 0x020006A6 RID: 1702
	internal static class GlobalizationMode
	{
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060035C8 RID: 13768 RVA: 0x000CD653 File Offset: 0x000CB853
		internal static bool Invariant { get; } = GlobalizationMode.GetGlobalizationInvariantMode();

		// Token: 0x060035C9 RID: 13769 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		private static bool GetGlobalizationInvariantMode()
		{
			return false;
		}
	}
}
