using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F5 RID: 245
	[CallbackIdentity(703)]
	[StructLayout(0, Pack = 8)]
	public struct SteamAPICallCompleted_t
	{
		// Token: 0x040002EF RID: 751
		public const int k_iCallback = 703;

		// Token: 0x040002F0 RID: 752
		public SteamAPICall_t m_hAsyncCall;

		// Token: 0x040002F1 RID: 753
		public int m_iCallback;

		// Token: 0x040002F2 RID: 754
		public uint m_cubParam;
	}
}
