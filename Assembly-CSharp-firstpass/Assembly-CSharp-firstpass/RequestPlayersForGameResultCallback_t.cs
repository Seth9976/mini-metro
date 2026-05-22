using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000085 RID: 133
	[CallbackIdentity(5212)]
	[StructLayout(0, Pack = 8)]
	public struct RequestPlayersForGameResultCallback_t
	{
		// Token: 0x04000160 RID: 352
		public const int k_iCallback = 5212;

		// Token: 0x04000161 RID: 353
		public EResult m_eResult;

		// Token: 0x04000162 RID: 354
		public ulong m_ullSearchID;

		// Token: 0x04000163 RID: 355
		public CSteamID m_SteamIDPlayerFound;

		// Token: 0x04000164 RID: 356
		public CSteamID m_SteamIDLobby;

		// Token: 0x04000165 RID: 357
		public PlayerAcceptState_t m_ePlayerAcceptState;

		// Token: 0x04000166 RID: 358
		public int m_nPlayerIndex;

		// Token: 0x04000167 RID: 359
		public int m_nTotalPlayersFound;

		// Token: 0x04000168 RID: 360
		public int m_nTotalPlayersAcceptedGame;

		// Token: 0x04000169 RID: 361
		public int m_nSuggestedTeamIndex;

		// Token: 0x0400016A RID: 362
		public ulong m_ullUniqueGameID;
	}
}
