using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006A RID: 106
	[CallbackIdentity(4524)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_ShowToolTip_t
	{
		// Token: 0x040000F5 RID: 245
		public const int k_iCallback = 4524;

		// Token: 0x040000F6 RID: 246
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000F7 RID: 247
		public string pchMsg;
	}
}
