using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A9 RID: 169
	[Serializable]
	public class DynamicStandbyThreshold : PlayFabBaseModel
	{
		// Token: 0x04000552 RID: 1362
		public double Multiplier;

		// Token: 0x04000553 RID: 1363
		public double TriggerThresholdPercentage;
	}
}
