using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DE RID: 734
	[Serializable]
	public class GameServerRegionsRequest : PlayFabRequestCommon
	{
		// Token: 0x0400108D RID: 4237
		public string BuildVersion;

		// Token: 0x0400108E RID: 4238
		public string TitleId;
	}
}
