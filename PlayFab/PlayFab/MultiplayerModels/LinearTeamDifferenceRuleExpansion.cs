using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class LinearTeamDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x0400061B RID: 1563
		public double Delta;

		// Token: 0x0400061C RID: 1564
		public double? Limit;

		// Token: 0x0400061D RID: 1565
		public uint SecondsBetweenExpansions;
	}
}
