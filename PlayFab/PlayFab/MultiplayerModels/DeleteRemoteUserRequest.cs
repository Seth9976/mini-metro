using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A6 RID: 166
	[Serializable]
	public class DeleteRemoteUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04000540 RID: 1344
		public string BuildId;

		// Token: 0x04000541 RID: 1345
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000542 RID: 1346
		public string Region;

		// Token: 0x04000543 RID: 1347
		public string Username;

		// Token: 0x04000544 RID: 1348
		public string VmId;
	}
}
