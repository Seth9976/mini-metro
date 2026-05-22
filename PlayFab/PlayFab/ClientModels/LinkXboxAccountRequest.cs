using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000369 RID: 873
	[Serializable]
	public class LinkXboxAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011CE RID: 4558
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011CF RID: 4559
		public bool? ForceLink;

		// Token: 0x040011D0 RID: 4560
		public string XboxToken;
	}
}
