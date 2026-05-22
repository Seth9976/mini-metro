using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000084 RID: 132
	[CallbackIdentity(5211)]
	[StructLayout(0, Pack = 8)]
	public struct RequestPlayersForGameProgressCallback_t
	{
		// Token: 0x0400015D RID: 349
		public const int k_iCallback = 5211;

		// Token: 0x0400015E RID: 350
		public EResult m_eResult;

		// Token: 0x0400015F RID: 351
		public ulong m_ullSearchID;
	}
}
