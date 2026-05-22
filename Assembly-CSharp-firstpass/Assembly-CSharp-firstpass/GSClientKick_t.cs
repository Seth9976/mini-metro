using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004C RID: 76
	[CallbackIdentity(203)]
	[StructLayout(0, Pack = 4)]
	public struct GSClientKick_t
	{
		// Token: 0x0400006D RID: 109
		public const int k_iCallback = 203;

		// Token: 0x0400006E RID: 110
		public CSteamID m_SteamID;

		// Token: 0x0400006F RID: 111
		public EDenyReason m_eDenyReason;
	}
}
