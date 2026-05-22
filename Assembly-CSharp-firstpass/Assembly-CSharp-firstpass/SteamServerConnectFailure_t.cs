using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000DA RID: 218
	[CallbackIdentity(102)]
	[StructLayout(0, Pack = 8)]
	public struct SteamServerConnectFailure_t
	{
		// Token: 0x04000290 RID: 656
		public const int k_iCallback = 102;

		// Token: 0x04000291 RID: 657
		public EResult m_eResult;

		// Token: 0x04000292 RID: 658
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bStillRetrying;
	}
}
