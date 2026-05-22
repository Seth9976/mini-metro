using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006B RID: 107
	[CallbackIdentity(4525)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_UpdateToolTip_t
	{
		// Token: 0x040000F8 RID: 248
		public const int k_iCallback = 4525;

		// Token: 0x040000F9 RID: 249
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000FA RID: 250
		public string pchMsg;
	}
}
