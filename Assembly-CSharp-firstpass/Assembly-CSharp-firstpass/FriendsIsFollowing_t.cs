using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000043 RID: 67
	[CallbackIdentity(345)]
	[StructLayout(0, Pack = 4)]
	public struct FriendsIsFollowing_t
	{
		// Token: 0x04000053 RID: 83
		public const int k_iCallback = 345;

		// Token: 0x04000054 RID: 84
		public EResult m_eResult;

		// Token: 0x04000055 RID: 85
		public CSteamID m_steamID;

		// Token: 0x04000056 RID: 86
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bIsFollowing;
	}
}
