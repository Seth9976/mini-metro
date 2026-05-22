using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200013F RID: 319
	[Serializable]
	public class UpdateBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x04000758 RID: 1880
		public string AliasId;

		// Token: 0x04000759 RID: 1881
		public string AliasName;

		// Token: 0x0400075A RID: 1882
		public List<BuildSelectionCriterion> BuildSelectionCriteria;

		// Token: 0x0400075B RID: 1883
		public Dictionary<string, string> CustomTags;
	}
}
