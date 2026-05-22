using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004A RID: 74
	[CallbackIdentity(201)]
	[StructLayout(0, Pack = 8)]
	public struct GSClientApprove_t
	{
		// Token: 0x04000066 RID: 102
		public const int k_iCallback = 201;

		// Token: 0x04000067 RID: 103
		public CSteamID m_SteamID;

		// Token: 0x04000068 RID: 104
		public CSteamID m_OwnerSteamID;
	}
}
