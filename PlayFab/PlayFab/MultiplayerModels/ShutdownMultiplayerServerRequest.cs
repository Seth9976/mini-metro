using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	public class ShutdownMultiplayerServerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000714 RID: 1812
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000715 RID: 1813
		public string SessionId;
	}
}
