using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000087 RID: 135
	[Serializable]
	public class CreateBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x04000484 RID: 1156
		public string AliasName;

		// Token: 0x04000485 RID: 1157
		public List<BuildSelectionCriterion> BuildSelectionCriteria;

		// Token: 0x04000486 RID: 1158
		public Dictionary<string, string> CustomTags;
	}
}
