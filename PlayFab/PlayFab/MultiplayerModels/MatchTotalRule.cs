using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010A RID: 266
	[Serializable]
	public class MatchTotalRule : PlayFabBaseModel
	{
		// Token: 0x04000697 RID: 1687
		public QueueRuleAttribute Attribute;

		// Token: 0x04000698 RID: 1688
		public MatchTotalRuleExpansion Expansion;

		// Token: 0x04000699 RID: 1689
		public double Max;

		// Token: 0x0400069A RID: 1690
		public double Min;

		// Token: 0x0400069B RID: 1691
		public string Name;

		// Token: 0x0400069C RID: 1692
		public uint? SecondsUntilOptional;

		// Token: 0x0400069D RID: 1693
		public double Weight;
	}
}
