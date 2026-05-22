using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B8 RID: 184
	[Serializable]
	public class GetAssetUploadUrlRequest : PlayFabRequestCommon
	{
		// Token: 0x0400058A RID: 1418
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400058B RID: 1419
		public string FileName;
	}
}
