using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class GetAssetDownloadUrlResponse : PlayFabResultCommon
	{
		// Token: 0x04000588 RID: 1416
		public string AssetDownloadUrl;

		// Token: 0x04000589 RID: 1417
		public string FileName;
	}
}
