using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public class CustomTeamSizeBalanceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400052F RID: 1327
		public List<OverrideUnsignedInt> DifferenceOverrides;

		// Token: 0x04000530 RID: 1328
		public uint SecondsBetweenExpansions;
	}
}
