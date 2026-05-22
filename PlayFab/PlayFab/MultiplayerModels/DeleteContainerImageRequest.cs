using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A4 RID: 164
	[Serializable]
	public class DeleteContainerImageRequest : PlayFabRequestCommon
	{
		// Token: 0x0400053C RID: 1340
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400053D RID: 1341
		public string ImageName;
	}
}
