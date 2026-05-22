using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EF RID: 751
	[Serializable]
	public class GetCharacterStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x040010B1 RID: 4273
		public Dictionary<string, int> CharacterStatistics;
	}
}
