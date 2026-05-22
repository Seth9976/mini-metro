using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C3 RID: 963
	[Serializable]
	public class StatisticUpdate : PlayFabBaseModel
	{
		// Token: 0x04001372 RID: 4978
		public string StatisticName;

		// Token: 0x04001373 RID: 4979
		public int Value;

		// Token: 0x04001374 RID: 4980
		public uint? Version;
	}
}
