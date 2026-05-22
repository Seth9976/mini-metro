using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000082 RID: 130
	[CallbackIdentity(5201)]
	[StructLayout(0, Pack = 8)]
	public struct SearchForGameProgressCallback_t
	{
		// Token: 0x0400014F RID: 335
		public const int k_iCallback = 5201;

		// Token: 0x04000150 RID: 336
		public ulong m_ullSearchID;

		// Token: 0x04000151 RID: 337
		public EResult m_eResult;

		// Token: 0x04000152 RID: 338
		public CSteamID m_lobbyID;

		// Token: 0x04000153 RID: 339
		public CSteamID m_steamIDEndedSearch;

		// Token: 0x04000154 RID: 340
		public int m_nSecondsRemainingEstimate;

		// Token: 0x04000155 RID: 341
		public int m_cPlayersSearching;
	}
}
