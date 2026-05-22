using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000083 RID: 131
	[CallbackIdentity(5202)]
	[StructLayout(0, Pack = 8)]
	public struct SearchForGameResultCallback_t
	{
		// Token: 0x04000156 RID: 342
		public const int k_iCallback = 5202;

		// Token: 0x04000157 RID: 343
		public ulong m_ullSearchID;

		// Token: 0x04000158 RID: 344
		public EResult m_eResult;

		// Token: 0x04000159 RID: 345
		public int m_nCountPlayersInGame;

		// Token: 0x0400015A RID: 346
		public int m_nCountAcceptedGame;

		// Token: 0x0400015B RID: 347
		public CSteamID m_steamIDHost;

		// Token: 0x0400015C RID: 348
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bFinalCallback;
	}
}
