using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200012F RID: 303
	[Serializable]
	public class StringEqualityRule : PlayFabBaseModel
	{
		// Token: 0x0400071C RID: 1820
		public QueueRuleAttribute Attribute;

		// Token: 0x0400071D RID: 1821
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x0400071E RID: 1822
		public string DefaultAttributeValue;

		// Token: 0x0400071F RID: 1823
		public StringEqualityRuleExpansion Expansion;

		// Token: 0x04000720 RID: 1824
		public string Name;

		// Token: 0x04000721 RID: 1825
		public uint? SecondsUntilOptional;

		// Token: 0x04000722 RID: 1826
		public double Weight;
	}
}
