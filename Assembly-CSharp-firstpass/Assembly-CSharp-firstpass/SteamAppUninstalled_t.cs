using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002D RID: 45
	[CallbackIdentity(3902)]
	[StructLayout(0, Pack = 8)]
	public struct SteamAppUninstalled_t
	{
		// Token: 0x0400000A RID: 10
		public const int k_iCallback = 3902;

		// Token: 0x0400000B RID: 11
		public AppId_t m_nAppID;
	}
}
