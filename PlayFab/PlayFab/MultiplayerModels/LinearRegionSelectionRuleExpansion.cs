using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E1 RID: 225
	[Serializable]
	public class LinearRegionSelectionRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000616 RID: 1558
		public uint Delta;

		// Token: 0x04000617 RID: 1559
		public uint Limit;

		// Token: 0x04000618 RID: 1560
		public uint SecondsBetweenExpansions;
	}
}
