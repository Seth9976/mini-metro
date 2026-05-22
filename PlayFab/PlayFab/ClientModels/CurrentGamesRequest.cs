using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CD RID: 717
	[Serializable]
	public class CurrentGamesRequest : PlayFabRequestCommon
	{
		// Token: 0x04001034 RID: 4148
		public string BuildVersion;

		// Token: 0x04001035 RID: 4149
		public string GameMode;

		// Token: 0x04001036 RID: 4150
		public Region? Region;

		// Token: 0x04001037 RID: 4151
		public string StatisticName;

		// Token: 0x04001038 RID: 4152
		public CollectionFilter TagFilter;
	}
}
