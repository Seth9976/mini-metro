using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000172 RID: 370
	[StructLayout(0, Pack = 8)]
	public struct SteamNetworkingQuickConnectionStatus
	{
		// Token: 0x04000A95 RID: 2709
		public ESteamNetworkingConnectionState m_eState;

		// Token: 0x04000A96 RID: 2710
		public int m_nPing;

		// Token: 0x04000A97 RID: 2711
		public float m_flConnectionQualityLocal;

		// Token: 0x04000A98 RID: 2712
		public float m_flConnectionQualityRemote;

		// Token: 0x04000A99 RID: 2713
		public float m_flOutPacketsPerSec;

		// Token: 0x04000A9A RID: 2714
		public float m_flOutBytesPerSec;

		// Token: 0x04000A9B RID: 2715
		public float m_flInPacketsPerSec;

		// Token: 0x04000A9C RID: 2716
		public float m_flInBytesPerSec;

		// Token: 0x04000A9D RID: 2717
		public int m_nSendRateBytesPerSecond;

		// Token: 0x04000A9E RID: 2718
		public int m_cbPendingUnreliable;

		// Token: 0x04000A9F RID: 2719
		public int m_cbPendingReliable;

		// Token: 0x04000AA0 RID: 2720
		public int m_cbSentUnackedReliable;

		// Token: 0x04000AA1 RID: 2721
		public SteamNetworkingMicroseconds m_usecQueueTime;

		// Token: 0x04000AA2 RID: 2722
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public uint[] reserved;
	}
}
