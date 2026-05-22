using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C9 RID: 201
	[CallbackIdentity(3402)]
	[StructLayout(0, Pack = 8)]
	public struct SteamUGCRequestUGCDetailsResult_t
	{
		// Token: 0x04000252 RID: 594
		public const int k_iCallback = 3402;

		// Token: 0x04000253 RID: 595
		public SteamUGCDetails_t m_details;

		// Token: 0x04000254 RID: 596
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
