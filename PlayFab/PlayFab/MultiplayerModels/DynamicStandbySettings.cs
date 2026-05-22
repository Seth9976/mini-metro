using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A8 RID: 168
	[Serializable]
	public class DynamicStandbySettings : PlayFabBaseModel
	{
		// Token: 0x0400054F RID: 1359
		public List<DynamicStandbyThreshold> DynamicFloorMultiplierThresholds;

		// Token: 0x04000550 RID: 1360
		public bool IsEnabled;

		// Token: 0x04000551 RID: 1361
		public int? RampDownSeconds;
	}
}
