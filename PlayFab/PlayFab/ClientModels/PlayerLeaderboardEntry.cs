using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000392 RID: 914
	[Serializable]
	public class PlayerLeaderboardEntry : PlayFabBaseModel
	{
		// Token: 0x040012C8 RID: 4808
		public string DisplayName;

		// Token: 0x040012C9 RID: 4809
		public string PlayFabId;

		// Token: 0x040012CA RID: 4810
		public int Position;

		// Token: 0x040012CB RID: 4811
		public PlayerProfileModel Profile;

		// Token: 0x040012CC RID: 4812
		public int StatValue;
	}
}
