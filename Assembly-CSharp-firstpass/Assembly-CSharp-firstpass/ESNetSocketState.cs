using System;

namespace Steamworks
{
	// Token: 0x0200011B RID: 283
	public enum ESNetSocketState
	{
		// Token: 0x040006CC RID: 1740
		k_ESNetSocketStateInvalid,
		// Token: 0x040006CD RID: 1741
		k_ESNetSocketStateConnected,
		// Token: 0x040006CE RID: 1742
		k_ESNetSocketStateInitiated = 10,
		// Token: 0x040006CF RID: 1743
		k_ESNetSocketStateLocalCandidatesFound,
		// Token: 0x040006D0 RID: 1744
		k_ESNetSocketStateReceivedRemoteCandidates,
		// Token: 0x040006D1 RID: 1745
		k_ESNetSocketStateChallengeHandshake = 15,
		// Token: 0x040006D2 RID: 1746
		k_ESNetSocketStateDisconnecting = 21,
		// Token: 0x040006D3 RID: 1747
		k_ESNetSocketStateLocalDisconnect,
		// Token: 0x040006D4 RID: 1748
		k_ESNetSocketStateTimeoutDuringConnect,
		// Token: 0x040006D5 RID: 1749
		k_ESNetSocketStateRemoteEndDisconnected,
		// Token: 0x040006D6 RID: 1750
		k_ESNetSocketStateConnectionBroken
	}
}
