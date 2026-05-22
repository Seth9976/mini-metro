using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000ED RID: 237
	[CallbackIdentity(1107)]
	[StructLayout(0, Pack = 8)]
	public struct NumberOfCurrentPlayers_t
	{
		// Token: 0x040002D9 RID: 729
		public const int k_iCallback = 1107;

		// Token: 0x040002DA RID: 730
		public byte m_bSuccess;

		// Token: 0x040002DB RID: 731
		public int m_cPlayers;
	}
}
