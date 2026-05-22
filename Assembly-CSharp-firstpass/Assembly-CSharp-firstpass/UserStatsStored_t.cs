using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E8 RID: 232
	[CallbackIdentity(1102)]
	[StructLayout(0, Pack = 8)]
	public struct UserStatsStored_t
	{
		// Token: 0x040002C2 RID: 706
		public const int k_iCallback = 1102;

		// Token: 0x040002C3 RID: 707
		public ulong m_nGameID;

		// Token: 0x040002C4 RID: 708
		public EResult m_eResult;
	}
}
