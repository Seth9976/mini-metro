using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FF RID: 255
	[Serializable]
	public class ListTitleMultiplayerServersQuotaChangesResponse : PlayFabResultCommon
	{
		// Token: 0x0400065F RID: 1631
		public List<QuotaChange> Changes;
	}
}
