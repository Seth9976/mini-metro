using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006C RID: 108
	[CallbackIdentity(4526)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_HideToolTip_t
	{
		// Token: 0x040000FB RID: 251
		public const int k_iCallback = 4526;

		// Token: 0x040000FC RID: 252
		public HHTMLBrowser unBrowserHandle;
	}
}
