using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BD RID: 701
	[Serializable]
	public class ConsumeItemResult : PlayFabResultCommon
	{
		// Token: 0x04000E77 RID: 3703
		public string ItemInstanceId;

		// Token: 0x04000E78 RID: 3704
		public int RemainingUses;
	}
}
