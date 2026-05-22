using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007E RID: 126
	[CallbackIdentity(510)]
	[StructLayout(0, Pack = 8)]
	public struct LobbyMatchList_t
	{
		// Token: 0x04000144 RID: 324
		public const int k_iCallback = 510;

		// Token: 0x04000145 RID: 325
		public uint m_nLobbiesMatching;
	}
}
