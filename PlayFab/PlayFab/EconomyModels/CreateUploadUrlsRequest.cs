using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001C6 RID: 454
	[Serializable]
	public class CreateUploadUrlsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A2B RID: 2603
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A2C RID: 2604
		public List<UploadInfo> Files;
	}
}
