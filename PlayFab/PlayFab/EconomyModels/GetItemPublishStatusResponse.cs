using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001ED RID: 493
	[Serializable]
	public class GetItemPublishStatusResponse : PlayFabResultCommon
	{
		// Token: 0x04000A8F RID: 2703
		public PublishResult? Result;

		// Token: 0x04000A90 RID: 2704
		public string StatusMessage;
	}
}
