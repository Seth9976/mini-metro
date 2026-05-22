using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public class CustomSetIntersectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400052B RID: 1323
		public List<OverrideUnsignedInt> MinIntersectionSizeOverrides;

		// Token: 0x0400052C RID: 1324
		public uint SecondsBetweenExpansions;
	}
}
