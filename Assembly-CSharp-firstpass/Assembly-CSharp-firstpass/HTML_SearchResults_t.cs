using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005F RID: 95
	[CallbackIdentity(4509)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_SearchResults_t
	{
		// Token: 0x040000C0 RID: 192
		public const int k_iCallback = 4509;

		// Token: 0x040000C1 RID: 193
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000C2 RID: 194
		public uint unResults;

		// Token: 0x040000C3 RID: 195
		public uint unCurrentMatch;
	}
}
