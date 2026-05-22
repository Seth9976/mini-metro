using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000DB RID: 219
	[CallbackIdentity(103)]
	[StructLayout(0, Pack = 8)]
	public struct SteamServersDisconnected_t
	{
		// Token: 0x04000293 RID: 659
		public const int k_iCallback = 103;

		// Token: 0x04000294 RID: 660
		public EResult m_eResult;
	}
}
