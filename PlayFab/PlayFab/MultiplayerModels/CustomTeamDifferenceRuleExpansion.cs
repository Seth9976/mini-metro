using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009D RID: 157
	[Serializable]
	public class CustomTeamDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400052D RID: 1325
		public List<OverrideDouble> DifferenceOverrides;

		// Token: 0x0400052E RID: 1326
		public uint SecondsBetweenExpansions;
	}
}
