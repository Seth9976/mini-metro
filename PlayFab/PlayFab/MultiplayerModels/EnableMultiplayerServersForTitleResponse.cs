using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AC RID: 172
	[Serializable]
	public class EnableMultiplayerServersForTitleResponse : PlayFabResultCommon
	{
		// Token: 0x04000555 RID: 1365
		public TitleMultiplayerServerEnabledStatus? Status;
	}
}
