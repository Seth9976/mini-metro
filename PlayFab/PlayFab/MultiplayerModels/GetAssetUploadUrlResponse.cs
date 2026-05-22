using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B9 RID: 185
	[Serializable]
	public class GetAssetUploadUrlResponse : PlayFabResultCommon
	{
		// Token: 0x0400058C RID: 1420
		public string AssetUploadUrl;

		// Token: 0x0400058D RID: 1421
		public string FileName;
	}
}
