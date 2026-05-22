using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000097 RID: 151
	[Serializable]
	public class CreateTitleMultiplayerServersQuotaChangeRequest : PlayFabRequestCommon
	{
		// Token: 0x0400051B RID: 1307
		public string ChangeDescription;

		// Token: 0x0400051C RID: 1308
		public List<CoreCapacityChange> Changes;

		// Token: 0x0400051D RID: 1309
		public string ContactEmail;

		// Token: 0x0400051E RID: 1310
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400051F RID: 1311
		public string Notes;

		// Token: 0x04000520 RID: 1312
		public DateTime? StartDate;
	}
}
