using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000415 RID: 1045
	[Serializable]
	public class UserSettings : PlayFabBaseModel
	{
		// Token: 0x0400145B RID: 5211
		public bool GatherDeviceInfo;

		// Token: 0x0400145C RID: 5212
		public bool GatherFocusInfo;

		// Token: 0x0400145D RID: 5213
		public bool NeedsAttribution;
	}
}
