using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public class BuildSelectionCriterion : PlayFabBaseModel
	{
		// Token: 0x0400045A RID: 1114
		public Dictionary<string, uint> BuildWeightDistribution;
	}
}
