using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030A RID: 778
	[Serializable]
	public class GetPlayerSegmentsResult : PlayFabResultCommon
	{
		// Token: 0x04001116 RID: 4374
		public List<GetSegmentResult> Segments;
	}
}
