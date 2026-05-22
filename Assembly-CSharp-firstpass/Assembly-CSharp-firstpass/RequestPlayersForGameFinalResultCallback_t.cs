using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000086 RID: 134
	[CallbackIdentity(5213)]
	[StructLayout(0, Pack = 8)]
	public struct RequestPlayersForGameFinalResultCallback_t
	{
		// Token: 0x0400016B RID: 363
		public const int k_iCallback = 5213;

		// Token: 0x0400016C RID: 364
		public EResult m_eResult;

		// Token: 0x0400016D RID: 365
		public ulong m_ullSearchID;

		// Token: 0x0400016E RID: 366
		public ulong m_ullUniqueGameID;
	}
}
