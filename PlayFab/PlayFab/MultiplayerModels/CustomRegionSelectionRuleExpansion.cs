using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public class CustomRegionSelectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000529 RID: 1321
		public List<OverrideUnsignedInt> MaxLatencyOverrides;

		// Token: 0x0400052A RID: 1322
		public uint SecondsBetweenExpansions;
	}
}
