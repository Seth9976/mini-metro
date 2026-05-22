using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000355 RID: 853
	[Serializable]
	public class LinkGameCenterAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011A3 RID: 4515
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011A4 RID: 4516
		public bool? ForceLink;

		// Token: 0x040011A5 RID: 4517
		public string GameCenterId;

		// Token: 0x040011A6 RID: 4518
		public string PublicKeyUrl;

		// Token: 0x040011A7 RID: 4519
		public string Salt;

		// Token: 0x040011A8 RID: 4520
		public string Signature;

		// Token: 0x040011A9 RID: 4521
		public string Timestamp;
	}
}
