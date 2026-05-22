using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011C RID: 284
	[Serializable]
	public class RegionSelectionRule : PlayFabBaseModel
	{
		// Token: 0x040006D5 RID: 1749
		public CustomRegionSelectionRuleExpansion CustomExpansion;

		// Token: 0x040006D6 RID: 1750
		public LinearRegionSelectionRuleExpansion LinearExpansion;

		// Token: 0x040006D7 RID: 1751
		public uint MaxLatency;

		// Token: 0x040006D8 RID: 1752
		public string Name;

		// Token: 0x040006D9 RID: 1753
		public string Path;

		// Token: 0x040006DA RID: 1754
		public uint? SecondsUntilOptional;

		// Token: 0x040006DB RID: 1755
		public double Weight;
	}
}
