using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000072 RID: 114
	[CallbackIdentity(4701)]
	[StructLayout(0, Pack = 8)]
	public struct SteamInventoryFullUpdate_t
	{
		// Token: 0x04000111 RID: 273
		public const int k_iCallback = 4701;

		// Token: 0x04000112 RID: 274
		public SteamInventoryResult_t m_handle;
	}
}
