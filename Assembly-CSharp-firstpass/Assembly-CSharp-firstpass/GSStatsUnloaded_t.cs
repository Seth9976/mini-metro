using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000056 RID: 86
	[CallbackIdentity(1108)]
	[StructLayout(0, Pack = 8)]
	public struct GSStatsUnloaded_t
	{
		// Token: 0x04000096 RID: 150
		public const int k_iCallback = 1108;

		// Token: 0x04000097 RID: 151
		public CSteamID m_steamIDUser;
	}
}
