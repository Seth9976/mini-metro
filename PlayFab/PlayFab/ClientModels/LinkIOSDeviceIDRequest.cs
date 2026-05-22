using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200035B RID: 859
	[Serializable]
	public class LinkIOSDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x040011B0 RID: 4528
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011B1 RID: 4529
		public string DeviceId;

		// Token: 0x040011B2 RID: 4530
		public string DeviceModel;

		// Token: 0x040011B3 RID: 4531
		public bool? ForceLink;

		// Token: 0x040011B4 RID: 4532
		public string OS;
	}
}
