using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FA RID: 250
	[Serializable]
	public class ListQosServersForTitleRequest : PlayFabRequestCommon
	{
		// Token: 0x04000655 RID: 1621
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000656 RID: 1622
		public bool? IncludeAllRegions;
	}
}
