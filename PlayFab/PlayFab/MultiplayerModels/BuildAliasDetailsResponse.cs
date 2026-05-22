using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000071 RID: 113
	[Serializable]
	public class BuildAliasDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x04000445 RID: 1093
		public string AliasId;

		// Token: 0x04000446 RID: 1094
		public string AliasName;

		// Token: 0x04000447 RID: 1095
		public List<BuildSelectionCriterion> BuildSelectionCriteria;
	}
}
