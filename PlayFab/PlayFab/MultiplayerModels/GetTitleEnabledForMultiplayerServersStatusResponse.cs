using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public class GetTitleEnabledForMultiplayerServersStatusResponse : PlayFabResultCommon
	{
		// Token: 0x040005F3 RID: 1523
		public TitleMultiplayerServerEnabledStatus? Status;
	}
}
