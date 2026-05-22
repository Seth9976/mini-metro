using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C4 RID: 964
	[Serializable]
	public class StatisticValue : PlayFabBaseModel
	{
		// Token: 0x04001375 RID: 4981
		public string StatisticName;

		// Token: 0x04001376 RID: 4982
		public int Value;

		// Token: 0x04001377 RID: 4983
		public uint Version;
	}
}
