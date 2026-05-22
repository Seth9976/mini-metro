using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000169 RID: 361
	[StructLayout(0, Pack = 8)]
	public struct SteamPartyBeaconLocation_t
	{
		// Token: 0x04000A52 RID: 2642
		public ESteamPartyBeaconLocationType m_eType;

		// Token: 0x04000A53 RID: 2643
		public ulong m_ulLocationID;
	}
}
