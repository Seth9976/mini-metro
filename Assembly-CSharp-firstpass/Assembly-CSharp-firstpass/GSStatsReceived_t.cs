using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000054 RID: 84
	[CallbackIdentity(1800)]
	[StructLayout(0, Pack = 4)]
	public struct GSStatsReceived_t
	{
		// Token: 0x04000090 RID: 144
		public const int k_iCallback = 1800;

		// Token: 0x04000091 RID: 145
		public EResult m_eResult;

		// Token: 0x04000092 RID: 146
		public CSteamID m_steamIDUser;
	}
}
