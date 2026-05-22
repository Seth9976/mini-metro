using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E0 RID: 224
	[Serializable]
	public class LinearDifferenceRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000613 RID: 1555
		public double Delta;

		// Token: 0x04000614 RID: 1556
		public double? Limit;

		// Token: 0x04000615 RID: 1557
		public uint SecondsBetweenExpansions;
	}
}
