using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class MultiplayerServerSummary : PlayFabBaseModel
	{
		// Token: 0x040006AF RID: 1711
		public List<ConnectedPlayer> ConnectedPlayers;

		// Token: 0x040006B0 RID: 1712
		public DateTime? LastStateTransitionTime;

		// Token: 0x040006B1 RID: 1713
		public string Region;

		// Token: 0x040006B2 RID: 1714
		public string ServerId;

		// Token: 0x040006B3 RID: 1715
		public string SessionId;

		// Token: 0x040006B4 RID: 1716
		public string State;

		// Token: 0x040006B5 RID: 1717
		public string VmId;
	}
}
