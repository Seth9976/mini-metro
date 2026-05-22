using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034B RID: 843
	[Serializable]
	public class LinkAndroidDeviceIDRequest : PlayFabRequestCommon
	{
		// Token: 0x0400118E RID: 4494
		public string AndroidDevice;

		// Token: 0x0400118F RID: 4495
		public string AndroidDeviceId;

		// Token: 0x04001190 RID: 4496
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001191 RID: 4497
		public bool? ForceLink;

		// Token: 0x04001192 RID: 4498
		public string OS;
	}
}
