using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000137 RID: 311
	[Serializable]
	public class TeamSizeBalanceRule : PlayFabBaseModel
	{
		// Token: 0x0400073D RID: 1853
		public CustomTeamSizeBalanceRuleExpansion CustomExpansion;

		// Token: 0x0400073E RID: 1854
		public uint Difference;

		// Token: 0x0400073F RID: 1855
		public LinearTeamSizeBalanceRuleExpansion LinearExpansion;

		// Token: 0x04000740 RID: 1856
		public string Name;

		// Token: 0x04000741 RID: 1857
		public uint? SecondsUntilOptional;
	}
}
