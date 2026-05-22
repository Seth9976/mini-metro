using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C5 RID: 965
	[Serializable]
	public class SteamPlayFabIdPair : PlayFabBaseModel
	{
		// Token: 0x04001378 RID: 4984
		public string PlayFabId;

		// Token: 0x04001379 RID: 4985
		public string SteamStringId;
	}
}
