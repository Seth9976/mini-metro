using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class TeamDifferenceRule : PlayFabBaseModel
	{
		// Token: 0x04000736 RID: 1846
		public QueueRuleAttribute Attribute;

		// Token: 0x04000737 RID: 1847
		public CustomTeamDifferenceRuleExpansion CustomExpansion;

		// Token: 0x04000738 RID: 1848
		public double DefaultAttributeValue;

		// Token: 0x04000739 RID: 1849
		public double Difference;

		// Token: 0x0400073A RID: 1850
		public LinearTeamDifferenceRuleExpansion LinearExpansion;

		// Token: 0x0400073B RID: 1851
		public string Name;

		// Token: 0x0400073C RID: 1852
		public uint? SecondsUntilOptional;
	}
}
