using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class DeleteCertificateRequest : PlayFabRequestCommon
	{
		// Token: 0x0400053A RID: 1338
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400053B RID: 1339
		public string Name;
	}
}
