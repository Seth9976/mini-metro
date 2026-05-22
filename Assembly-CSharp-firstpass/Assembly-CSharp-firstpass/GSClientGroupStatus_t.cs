using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000050 RID: 80
	[CallbackIdentity(208)]
	[StructLayout(0, Pack = 1)]
	public struct GSClientGroupStatus_t
	{
		// Token: 0x0400007B RID: 123
		public const int k_iCallback = 208;

		// Token: 0x0400007C RID: 124
		public CSteamID m_SteamIDUser;

		// Token: 0x0400007D RID: 125
		public CSteamID m_SteamIDGroup;

		// Token: 0x0400007E RID: 126
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bMember;

		// Token: 0x0400007F RID: 127
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bOfficer;
	}
}
