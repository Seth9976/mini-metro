using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008B RID: 139
	[CallbackIdentity(5303)]
	[StructLayout(0, Pack = 8)]
	public struct ReservationNotificationCallback_t
	{
		// Token: 0x0400017E RID: 382
		public const int k_iCallback = 5303;

		// Token: 0x0400017F RID: 383
		public PartyBeaconID_t m_ulBeaconID;

		// Token: 0x04000180 RID: 384
		public CSteamID m_steamIDJoiner;
	}
}
