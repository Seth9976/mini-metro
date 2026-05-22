using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000063 RID: 99
	[CallbackIdentity(4513)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_LinkAtPosition_t
	{
		// Token: 0x040000D6 RID: 214
		public const int k_iCallback = 4513;

		// Token: 0x040000D7 RID: 215
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000D8 RID: 216
		public uint x;

		// Token: 0x040000D9 RID: 217
		public uint y;

		// Token: 0x040000DA RID: 218
		public string pchURL;

		// Token: 0x040000DB RID: 219
		[MarshalAs(UnmanagedType.I1)]
		public bool bInput;

		// Token: 0x040000DC RID: 220
		[MarshalAs(UnmanagedType.I1)]
		public bool bLiveLink;
	}
}
