using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000108 RID: 264
	[Serializable]
	public class MatchmakingQueueConfig : PlayFabBaseModel
	{
		// Token: 0x04000683 RID: 1667
		public BuildAliasParams BuildAliasParams;

		// Token: 0x04000684 RID: 1668
		public string BuildId;

		// Token: 0x04000685 RID: 1669
		public List<DifferenceRule> DifferenceRules;

		// Token: 0x04000686 RID: 1670
		public List<MatchTotalRule> MatchTotalRules;

		// Token: 0x04000687 RID: 1671
		public uint MaxMatchSize;

		// Token: 0x04000688 RID: 1672
		public uint? MaxTicketSize;

		// Token: 0x04000689 RID: 1673
		public uint MinMatchSize;

		// Token: 0x0400068A RID: 1674
		public string Name;

		// Token: 0x0400068B RID: 1675
		public RegionSelectionRule RegionSelectionRule;

		// Token: 0x0400068C RID: 1676
		public bool ServerAllocationEnabled;

		// Token: 0x0400068D RID: 1677
		public List<SetIntersectionRule> SetIntersectionRules;

		// Token: 0x0400068E RID: 1678
		public StatisticsVisibilityToPlayers StatisticsVisibilityToPlayers;

		// Token: 0x0400068F RID: 1679
		public List<StringEqualityRule> StringEqualityRules;

		// Token: 0x04000690 RID: 1680
		public List<TeamDifferenceRule> TeamDifferenceRules;

		// Token: 0x04000691 RID: 1681
		public List<MatchmakingQueueTeam> Teams;

		// Token: 0x04000692 RID: 1682
		public TeamSizeBalanceRule TeamSizeBalanceRule;

		// Token: 0x04000693 RID: 1683
		public TeamTicketSizeSimilarityRule TeamTicketSizeSimilarityRule;
	}
}
