using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005B RID: 91
	[CallbackIdentity(4505)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_URLChanged_t
	{
		// Token: 0x040000AF RID: 175
		public const int k_iCallback = 4505;

		// Token: 0x040000B0 RID: 176
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000B1 RID: 177
		public string pchURL;

		// Token: 0x040000B2 RID: 178
		public string pchPostData;

		// Token: 0x040000B3 RID: 179
		[MarshalAs(UnmanagedType.I1)]
		public bool bIsRedirect;

		// Token: 0x040000B4 RID: 180
		public string pchPageTitle;

		// Token: 0x040000B5 RID: 181
		[MarshalAs(UnmanagedType.I1)]
		public bool bNewNavigation;
	}
}
