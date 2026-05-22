using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002CE RID: 718
	[Serializable]
	public class CurrentGamesResult : PlayFabResultCommon
	{
		// Token: 0x04001039 RID: 4153
		public int GameCount;

		// Token: 0x0400103A RID: 4154
		public List<GameInfo> Games;

		// Token: 0x0400103B RID: 4155
		public int PlayerCount;
	}
}
