using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000EE RID: 238
	[CallbackIdentity(1108)]
	[StructLayout(0, Pack = 8)]
	public struct UserStatsUnloaded_t
	{
		// Token: 0x040002DC RID: 732
		public const int k_iCallback = 1108;

		// Token: 0x040002DD RID: 733
		public CSteamID m_steamIDUser;
	}
}
