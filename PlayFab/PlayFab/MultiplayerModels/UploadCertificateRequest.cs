using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000144 RID: 324
	[Serializable]
	public class UploadCertificateRequest : PlayFabRequestCommon
	{
		// Token: 0x04000772 RID: 1906
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000773 RID: 1907
		public Certificate GameCertificate;
	}
}
