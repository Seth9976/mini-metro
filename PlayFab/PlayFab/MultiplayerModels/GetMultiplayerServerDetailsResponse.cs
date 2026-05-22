using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C8 RID: 200
	[Serializable]
	public class GetMultiplayerServerDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x040005CB RID: 1483
		public string BuildId;

		// Token: 0x040005CC RID: 1484
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x040005CD RID: 1485
		public string FQDN;

		// Token: 0x040005CE RID: 1486
		public string IPV4Address;

		// Token: 0x040005CF RID: 1487
		public DateTime? LastStateTransitionTime;

		// Token: 0x040005D0 RID: 1488
		public List<Port> Ports;

		// Token: 0x040005D1 RID: 1489
		public string Region;

		// Token: 0x040005D2 RID: 1490
		public string ServerId;

		// Token: 0x040005D3 RID: 1491
		public string SessionId;

		// Token: 0x040005D4 RID: 1492
		public string State;

		// Token: 0x040005D5 RID: 1493
		public string VmId;
	}
}
