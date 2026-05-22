using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000305 RID: 773
	[Serializable]
	public class GetPlayerCombinedInfoResult : PlayFabResultCommon
	{
		// Token: 0x04001103 RID: 4355
		public GetPlayerCombinedInfoResultPayload InfoResultPayload;

		// Token: 0x04001104 RID: 4356
		public string PlayFabId;
	}
}
