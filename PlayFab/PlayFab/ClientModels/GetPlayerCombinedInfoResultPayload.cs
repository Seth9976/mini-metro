using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000306 RID: 774
	[Serializable]
	public class GetPlayerCombinedInfoResultPayload : PlayFabBaseModel
	{
		// Token: 0x04001105 RID: 4357
		public UserAccountInfo AccountInfo;

		// Token: 0x04001106 RID: 4358
		public List<CharacterInventory> CharacterInventories;

		// Token: 0x04001107 RID: 4359
		public List<CharacterResult> CharacterList;

		// Token: 0x04001108 RID: 4360
		public PlayerProfileModel PlayerProfile;

		// Token: 0x04001109 RID: 4361
		public List<StatisticValue> PlayerStatistics;

		// Token: 0x0400110A RID: 4362
		public Dictionary<string, string> TitleData;

		// Token: 0x0400110B RID: 4363
		public Dictionary<string, UserDataRecord> UserData;

		// Token: 0x0400110C RID: 4364
		public uint UserDataVersion;

		// Token: 0x0400110D RID: 4365
		public List<ItemInstance> UserInventory;

		// Token: 0x0400110E RID: 4366
		public Dictionary<string, UserDataRecord> UserReadOnlyData;

		// Token: 0x0400110F RID: 4367
		public uint UserReadOnlyDataVersion;

		// Token: 0x04001110 RID: 4368
		public Dictionary<string, int> UserVirtualCurrency;

		// Token: 0x04001111 RID: 4369
		public Dictionary<string, VirtualCurrencyRechargeTime> UserVirtualCurrencyRechargeTimes;
	}
}
