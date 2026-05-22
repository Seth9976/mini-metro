using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B6 RID: 694
	[Serializable]
	public class CharacterLeaderboardEntry : PlayFabBaseModel
	{
		// Token: 0x04000E5E RID: 3678
		public string CharacterId;

		// Token: 0x04000E5F RID: 3679
		public string CharacterName;

		// Token: 0x04000E60 RID: 3680
		public string CharacterType;

		// Token: 0x04000E61 RID: 3681
		public string DisplayName;

		// Token: 0x04000E62 RID: 3682
		public string PlayFabId;

		// Token: 0x04000E63 RID: 3683
		public int Position;

		// Token: 0x04000E64 RID: 3684
		public int StatValue;
	}
}
