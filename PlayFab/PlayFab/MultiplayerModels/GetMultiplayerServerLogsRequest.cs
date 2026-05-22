using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C9 RID: 201
	[Serializable]
	public class GetMultiplayerServerLogsRequest : PlayFabRequestCommon
	{
		// Token: 0x040005D6 RID: 1494
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005D7 RID: 1495
		public string ServerId;
	}
}
