using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F0 RID: 240
	[Serializable]
	public class ListContainerImageTagsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000640 RID: 1600
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000641 RID: 1601
		public string ImageName;
	}
}
