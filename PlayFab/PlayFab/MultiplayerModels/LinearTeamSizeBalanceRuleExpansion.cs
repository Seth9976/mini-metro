using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E4 RID: 228
	[Serializable]
	public class LinearTeamSizeBalanceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400061E RID: 1566
		public uint Delta;

		// Token: 0x0400061F RID: 1567
		public uint? Limit;

		// Token: 0x04000620 RID: 1568
		public uint SecondsBetweenExpansions;
	}
}
