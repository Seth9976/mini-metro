using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000060 RID: 96
	[CallbackIdentity(4510)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_CanGoBackAndForward_t
	{
		// Token: 0x040000C4 RID: 196
		public const int k_iCallback = 4510;

		// Token: 0x040000C5 RID: 197
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000C6 RID: 198
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoBack;

		// Token: 0x040000C7 RID: 199
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoForward;
	}
}
