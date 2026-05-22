using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000057 RID: 87
	[CallbackIdentity(4501)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_BrowserReady_t
	{
		// Token: 0x04000098 RID: 152
		public const int k_iCallback = 4501;

		// Token: 0x04000099 RID: 153
		public HHTMLBrowser unBrowserHandle;
	}
}
