using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E7 RID: 999
	[Serializable]
	public class UnlinkNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
	{
		// Token: 0x040013DD RID: 5085
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013DE RID: 5086
		public string NintendoSwitchDeviceId;
	}
}
