using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000068 RID: 104
	[CallbackIdentity(4522)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_SetCursor_t
	{
		// Token: 0x040000EF RID: 239
		public const int k_iCallback = 4522;

		// Token: 0x040000F0 RID: 240
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000F1 RID: 241
		public uint eMouseCursor;
	}
}
