using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000304 RID: 772
	[Serializable]
	public class GetPlayerCombinedInfoRequestParams : PlayFabBaseModel
	{
		// Token: 0x040010F4 RID: 4340
		public bool GetCharacterInventories;

		// Token: 0x040010F5 RID: 4341
		public bool GetCharacterList;

		// Token: 0x040010F6 RID: 4342
		public bool GetPlayerProfile;

		// Token: 0x040010F7 RID: 4343
		public bool GetPlayerStatistics;

		// Token: 0x040010F8 RID: 4344
		public bool GetTitleData;

		// Token: 0x040010F9 RID: 4345
		public bool GetUserAccountInfo;

		// Token: 0x040010FA RID: 4346
		public bool GetUserData;

		// Token: 0x040010FB RID: 4347
		public bool GetUserInventory;

		// Token: 0x040010FC RID: 4348
		public bool GetUserReadOnlyData;

		// Token: 0x040010FD RID: 4349
		public bool GetUserVirtualCurrency;

		// Token: 0x040010FE RID: 4350
		public List<string> PlayerStatisticNames;

		// Token: 0x040010FF RID: 4351
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04001100 RID: 4352
		public List<string> TitleDataKeys;

		// Token: 0x04001101 RID: 4353
		public List<string> UserDataKeys;

		// Token: 0x04001102 RID: 4354
		public List<string> UserReadOnlyDataKeys;
	}
}
