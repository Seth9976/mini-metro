using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000062 RID: 98
	[CallbackIdentity(4512)]
	[StructLayout(0, Pack = 8)]
	public struct HTML_VerticalScroll_t
	{
		// Token: 0x040000CF RID: 207
		public const int k_iCallback = 4512;

		// Token: 0x040000D0 RID: 208
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000D1 RID: 209
		public uint unScrollMax;

		// Token: 0x040000D2 RID: 210
		public uint unScrollCurrent;

		// Token: 0x040000D3 RID: 211
		public float flPageScale;

		// Token: 0x040000D4 RID: 212
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x040000D5 RID: 213
		public uint unPageSize;
	}
}
