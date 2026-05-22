using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000044 RID: 68
	[CallbackIdentity(346)]
	[StructLayout(0, Pack = 4)]
	public struct FriendsEnumerateFollowingList_t
	{
		// Token: 0x04000057 RID: 87
		public const int k_iCallback = 346;

		// Token: 0x04000058 RID: 88
		public EResult m_eResult;

		// Token: 0x04000059 RID: 89
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public CSteamID[] m_rgSteamID;

		// Token: 0x0400005A RID: 90
		public int m_nResultsReturned;

		// Token: 0x0400005B RID: 91
		public int m_nTotalResultCount;
	}
}
