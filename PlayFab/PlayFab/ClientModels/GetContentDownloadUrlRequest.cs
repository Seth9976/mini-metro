using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F0 RID: 752
	[Serializable]
	public class GetContentDownloadUrlRequest : PlayFabRequestCommon
	{
		// Token: 0x040010B2 RID: 4274
		public string HttpMethod;

		// Token: 0x040010B3 RID: 4275
		public string Key;

		// Token: 0x040010B4 RID: 4276
		public bool? ThruCDN;
	}
}
