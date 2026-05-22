using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E4 RID: 740
	[Serializable]
	public class GetAdPlacementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001099 RID: 4249
		public string AppId;

		// Token: 0x0400109A RID: 4250
		public NameIdentifier Identifier;
	}
}
