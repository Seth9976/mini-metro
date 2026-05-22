using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E2 RID: 994
	[Serializable]
	public class UnlinkIOSDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D9 RID: 5081
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013DA RID: 5082
		public string DeviceId;
	}
}
