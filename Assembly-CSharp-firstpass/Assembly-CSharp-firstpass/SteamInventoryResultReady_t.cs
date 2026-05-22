using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000071 RID: 113
	[CallbackIdentity(4700)]
	[StructLayout(0, Pack = 8)]
	public struct SteamInventoryResultReady_t
	{
		// Token: 0x0400010E RID: 270
		public const int k_iCallback = 4700;

		// Token: 0x0400010F RID: 271
		public SteamInventoryResult_t m_handle;

		// Token: 0x04000110 RID: 272
		public EResult m_result;
	}
}
