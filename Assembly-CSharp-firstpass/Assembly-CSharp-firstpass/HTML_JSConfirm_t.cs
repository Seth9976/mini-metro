using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000065 RID: 101
	[CallbackIdentity(4515)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_JSConfirm_t
	{
		// Token: 0x040000E0 RID: 224
		public const int k_iCallback = 4515;

		// Token: 0x040000E1 RID: 225
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000E2 RID: 226
		public string pchMessage;
	}
}
