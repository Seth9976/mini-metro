using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D3 RID: 979
	[Serializable]
	public class UnlinkAndroidDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x040013CE RID: 5070
		public string AndroidDeviceId;

		// Token: 0x040013CF RID: 5071
		public Dictionary<string, string> CustomTags;
	}
}
