using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000272 RID: 626
	[Serializable]
	public class PostFunctionResultForPlayerTriggeredActionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D64 RID: 3428
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D65 RID: 3429
		public EntityKey Entity;

		// Token: 0x04000D66 RID: 3430
		public ExecuteFunctionResult FunctionResult;

		// Token: 0x04000D67 RID: 3431
		public PlayerProfileModel PlayerProfile;

		// Token: 0x04000D68 RID: 3432
		public PlayStreamEventEnvelopeModel PlayStreamEventEnvelope;
	}
}
