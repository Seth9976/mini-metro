using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class CreateRemoteUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04000508 RID: 1288
		public string BuildId;

		// Token: 0x04000509 RID: 1289
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400050A RID: 1290
		public DateTime? ExpirationTime;

		// Token: 0x0400050B RID: 1291
		public string Region;

		// Token: 0x0400050C RID: 1292
		public string Username;

		// Token: 0x0400050D RID: 1293
		public string VmId;
	}
}
