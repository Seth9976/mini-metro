using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000360 RID: 864
	[Serializable]
	public class LinkNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
	{
		// Token: 0x040011BC RID: 4540
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011BD RID: 4541
		public bool? ForceLink;

		// Token: 0x040011BE RID: 4542
		public string NintendoSwitchDeviceId;
	}
}
