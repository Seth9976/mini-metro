using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000129 RID: 297
	[Serializable]
	public class SetIntersectionRule : PlayFabBaseModel
	{
		// Token: 0x04000709 RID: 1801
		public QueueRuleAttribute Attribute;

		// Token: 0x0400070A RID: 1802
		public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior;

		// Token: 0x0400070B RID: 1803
		public CustomSetIntersectionRuleExpansion CustomExpansion;

		// Token: 0x0400070C RID: 1804
		public List<string> DefaultAttributeValue;

		// Token: 0x0400070D RID: 1805
		public LinearSetIntersectionRuleExpansion LinearExpansion;

		// Token: 0x0400070E RID: 1806
		public uint MinIntersectionSize;

		// Token: 0x0400070F RID: 1807
		public string Name;

		// Token: 0x04000710 RID: 1808
		public uint? SecondsUntilOptional;

		// Token: 0x04000711 RID: 1809
		public double Weight;
	}
}
