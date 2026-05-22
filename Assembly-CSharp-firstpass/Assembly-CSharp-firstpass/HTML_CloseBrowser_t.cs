using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005A RID: 90
	[CallbackIdentity(4504)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_CloseBrowser_t
	{
		// Token: 0x040000AD RID: 173
		public const int k_iCallback = 4504;

		// Token: 0x040000AE RID: 174
		public HHTMLBrowser unBrowserHandle;
	}
}
