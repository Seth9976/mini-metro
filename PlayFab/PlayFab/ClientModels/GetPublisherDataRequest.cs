using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200032D RID: 813
	[Serializable]
	public class GetPublisherDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04001142 RID: 4418
		public List<string> Keys;
	}
}
