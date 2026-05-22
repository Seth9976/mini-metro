using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004F RID: 79
	[CallbackIdentity(207)]
	[StructLayout(0, Pack = 8)]
	public struct GSGameplayStats_t
	{
		// Token: 0x04000076 RID: 118
		public const int k_iCallback = 207;

		// Token: 0x04000077 RID: 119
		public EResult m_eResult;

		// Token: 0x04000078 RID: 120
		public int m_nRank;

		// Token: 0x04000079 RID: 121
		public uint m_unTotalConnects;

		// Token: 0x0400007A RID: 122
		public uint m_unTotalMinutesPlayed;
	}
}
