using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006D RID: 109
	[CallbackIdentity(4527)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_BrowserRestarted_t
	{
		// Token: 0x040000FD RID: 253
		public const int k_iCallback = 4527;

		// Token: 0x040000FE RID: 254
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000FF RID: 255
		public HHTMLBrowser unOldBrowserHandle;
	}
}
