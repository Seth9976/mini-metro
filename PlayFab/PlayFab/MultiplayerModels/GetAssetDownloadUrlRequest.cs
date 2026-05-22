using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class GetAssetDownloadUrlRequest : PlayFabRequestCommon
	{
		// Token: 0x04000586 RID: 1414
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000587 RID: 1415
		public string FileName;
	}
}
