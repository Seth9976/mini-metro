using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005D RID: 93
	[CallbackIdentity(4507)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_OpenLinkInNewTab_t
	{
		// Token: 0x040000BA RID: 186
		public const int k_iCallback = 4507;

		// Token: 0x040000BB RID: 187
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000BC RID: 188
		public string pchURL;
	}
}
