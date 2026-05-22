using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public class CustomDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000527 RID: 1319
		public List<OverrideDouble> DifferenceOverrides;

		// Token: 0x04000528 RID: 1320
		public uint SecondsBetweenExpansions;
	}
}
