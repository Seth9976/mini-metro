using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A7 RID: 167
	[Serializable]
	public class DifferenceRule : PlayFabBaseModel
	{
		// Token: 0x04000545 RID: 1349
		public QueueRuleAttribute Attribute;

		// Token: 0x04000546 RID: 1350
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x04000547 RID: 1351
		public CustomDifferenceRuleExpansion CustomExpansion;

		// Token: 0x04000548 RID: 1352
		public double? DefaultAttributeValue;

		// Token: 0x04000549 RID: 1353
		public double Difference;

		// Token: 0x0400054A RID: 1354
		public LinearDifferenceRuleExpansion LinearExpansion;

		// Token: 0x0400054B RID: 1355
		public AttributeMergeFunction MergeFunction;

		// Token: 0x0400054C RID: 1356
		public string Name;

		// Token: 0x0400054D RID: 1357
		public uint? SecondsUntilOptional;

		// Token: 0x0400054E RID: 1358
		public double Weight;
	}
}
