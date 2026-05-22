using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003AA RID: 938
	[Serializable]
	public class RemoveGenericIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04001335 RID: 4917
		public GenericServiceId GenericId;
	}
}
