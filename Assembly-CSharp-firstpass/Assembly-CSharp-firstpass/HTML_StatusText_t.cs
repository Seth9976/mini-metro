using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000069 RID: 105
	[CallbackIdentity(4523)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_StatusText_t
	{
		// Token: 0x040000F2 RID: 242
		public const int k_iCallback = 4523;

		// Token: 0x040000F3 RID: 243
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000F4 RID: 244
		public string pchMsg;
	}
}
