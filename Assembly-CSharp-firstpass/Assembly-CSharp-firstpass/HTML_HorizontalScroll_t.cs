using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000061 RID: 97
	[CallbackIdentity(4511)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_HorizontalScroll_t
	{
		// Token: 0x040000C8 RID: 200
		public const int k_iCallback = 4511;

		// Token: 0x040000C9 RID: 201
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000CA RID: 202
		public uint unScrollMax;

		// Token: 0x040000CB RID: 203
		public uint unScrollCurrent;

		// Token: 0x040000CC RID: 204
		public float flPageScale;

		// Token: 0x040000CD RID: 205
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x040000CE RID: 206
		public uint unPageSize;
	}
}
