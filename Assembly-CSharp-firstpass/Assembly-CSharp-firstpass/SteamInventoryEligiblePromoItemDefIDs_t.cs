using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000074 RID: 116
	[CallbackIdentity(4703)]
	[StructLayout(0, Pack = 8)]
	public struct SteamInventoryEligiblePromoItemDefIDs_t
	{
		// Token: 0x04000114 RID: 276
		public const int k_iCallback = 4703;

		// Token: 0x04000115 RID: 277
		public EResult m_result;

		// Token: 0x04000116 RID: 278
		public CSteamID m_steamID;

		// Token: 0x04000117 RID: 279
		public int m_numEligiblePromoItemDefs;

		// Token: 0x04000118 RID: 280
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
