using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000121 RID: 289
	[Serializable]
	public class RequestMultiplayerServerResponse : PlayFabResultCommon
	{
		// Token: 0x040006E9 RID: 1769
		public string BuildId;

		// Token: 0x040006EA RID: 1770
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x040006EB RID: 1771
		public string FQDN;

		// Token: 0x040006EC RID: 1772
		public string IPV4Address;

		// Token: 0x040006ED RID: 1773
		public DateTime? LastStateTransitionTime;

		// Token: 0x040006EE RID: 1774
		public List<Port> Ports;

		// Token: 0x040006EF RID: 1775
		public string Region;

		// Token: 0x040006F0 RID: 1776
		public string ServerId;

		// Token: 0x040006F1 RID: 1777
		public string SessionId;

		// Token: 0x040006F2 RID: 1778
		public string State;

		// Token: 0x040006F3 RID: 1779
		public string VmId;
	}
}
