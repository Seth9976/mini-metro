using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000075 RID: 117
	[CallbackIdentity(4704)]
	[StructLayout(0, Pack = 8)]
	public struct SteamInventoryStartPurchaseResult_t
	{
		// Token: 0x04000119 RID: 281
		public const int k_iCallback = 4704;

		// Token: 0x0400011A RID: 282
		public EResult m_result;

		// Token: 0x0400011B RID: 283
		public ulong m_ulOrderID;

		// Token: 0x0400011C RID: 284
		public ulong m_ulTransID;
	}
}
