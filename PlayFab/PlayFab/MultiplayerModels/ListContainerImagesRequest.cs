using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EE RID: 238
	[Serializable]
	public class ListContainerImagesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400063A RID: 1594
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400063B RID: 1595
		public int? PageSize;

		// Token: 0x0400063C RID: 1596
		public string SkipToken;
	}
}
