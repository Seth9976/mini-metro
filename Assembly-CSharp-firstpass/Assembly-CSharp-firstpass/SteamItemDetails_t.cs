using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000168 RID: 360
	[StructLayout(0, Pack = 8)]
	public struct SteamItemDetails_t
	{
		// Token: 0x04000A4E RID: 2638
		public SteamItemInstanceID_t m_itemId;

		// Token: 0x04000A4F RID: 2639
		public SteamItemDef_t m_iDefinition;

		// Token: 0x04000A50 RID: 2640
		public ushort m_unQuantity;

		// Token: 0x04000A51 RID: 2641
		public ushort m_unFlags;
	}
}
