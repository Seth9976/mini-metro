using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DF RID: 735
	[Serializable]
	public class GameServerRegionsResult : PlayFabResultCommon
	{
		// Token: 0x0400108F RID: 4239
		public List<RegionInfo> Regions;
	}
}
