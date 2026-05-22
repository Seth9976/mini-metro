using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class DeleteAssetRequest : PlayFabRequestCommon
	{
		// Token: 0x04000531 RID: 1329
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000532 RID: 1330
		public string FileName;
	}
}
