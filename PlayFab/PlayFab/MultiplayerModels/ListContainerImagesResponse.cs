using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EF RID: 239
	[Serializable]
	public class ListContainerImagesResponse : PlayFabResultCommon
	{
		// Token: 0x0400063D RID: 1597
		public List<string> Images;

		// Token: 0x0400063E RID: 1598
		public int PageSize;

		// Token: 0x0400063F RID: 1599
		public string SkipToken;
	}
}
