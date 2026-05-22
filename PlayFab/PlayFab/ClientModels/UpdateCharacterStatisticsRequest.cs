using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F8 RID: 1016
	[Serializable]
	public class UpdateCharacterStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x040013FA RID: 5114
		public string CharacterId;

		// Token: 0x040013FB RID: 5115
		public Dictionary<string, int> CharacterStatistics;

		// Token: 0x040013FC RID: 5116
		public Dictionary<string, string> CustomTags;
	}
}
