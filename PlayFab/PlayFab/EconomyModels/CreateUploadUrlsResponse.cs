using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public class CreateUploadUrlsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A2D RID: 2605
		public List<UploadUrlMetadata> UploadUrls;
	}
}
