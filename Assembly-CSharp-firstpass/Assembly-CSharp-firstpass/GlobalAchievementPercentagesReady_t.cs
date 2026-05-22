using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F0 RID: 240
	[CallbackIdentity(1110)]
	[StructLayout(0, Pack = 8)]
	public struct GlobalAchievementPercentagesReady_t
	{
		// Token: 0x040002E3 RID: 739
		public const int k_iCallback = 1110;

		// Token: 0x040002E4 RID: 740
		public ulong m_nGameID;

		// Token: 0x040002E5 RID: 741
		public EResult m_eResult;
	}
}
