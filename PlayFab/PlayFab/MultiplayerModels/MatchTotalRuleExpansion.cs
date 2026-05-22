using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010B RID: 267
	[Serializable]
	public class MatchTotalRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400069E RID: 1694
		public List<OverrideDouble> MaxOverrides;

		// Token: 0x0400069F RID: 1695
		public List<OverrideDouble> MinOverrides;

		// Token: 0x040006A0 RID: 1696
		public uint SecondsBetweenExpansions;
	}
}
