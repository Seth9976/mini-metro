using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E5 RID: 741
	[Serializable]
	public class GetAdPlacementsResult : PlayFabResultCommon
	{
		// Token: 0x0400109B RID: 4251
		public List<AdPlacementDetails> AdPlacements;
	}
}
