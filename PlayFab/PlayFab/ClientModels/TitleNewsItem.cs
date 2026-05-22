using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003CD RID: 973
	[Serializable]
	public class TitleNewsItem : PlayFabBaseModel
	{
		// Token: 0x0400139C RID: 5020
		public string Body;

		// Token: 0x0400139D RID: 5021
		public string NewsId;

		// Token: 0x0400139E RID: 5022
		public DateTime Timestamp;

		// Token: 0x0400139F RID: 5023
		public string Title;
	}
}
