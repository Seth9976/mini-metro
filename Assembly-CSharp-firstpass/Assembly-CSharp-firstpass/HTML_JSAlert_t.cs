using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000064 RID: 100
	[CallbackIdentity(4514)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_JSAlert_t
	{
		// Token: 0x040000DD RID: 221
		public const int k_iCallback = 4514;

		// Token: 0x040000DE RID: 222
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000DF RID: 223
		public string pchMessage;
	}
}
