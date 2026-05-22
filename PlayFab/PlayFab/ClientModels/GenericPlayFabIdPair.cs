using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E0 RID: 736
	[Serializable]
	public class GenericPlayFabIdPair : PlayFabBaseModel
	{
		// Token: 0x04001090 RID: 4240
		public GenericServiceId GenericId;

		// Token: 0x04001091 RID: 4241
		public string PlayFabId;
	}
}
