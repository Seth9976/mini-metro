using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003E RID: 62
	[CallbackIdentity(340)]
	[StructLayout(0, Pack = 1)]
	public struct GameConnectedChatLeave_t
	{
		// Token: 0x04000042 RID: 66
		public const int k_iCallback = 340;

		// Token: 0x04000043 RID: 67
		public CSteamID m_steamIDClanChat;

		// Token: 0x04000044 RID: 68
		public CSteamID m_steamIDUser;

		// Token: 0x04000045 RID: 69
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bKicked;

		// Token: 0x04000046 RID: 70
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bDropped;
	}
}
