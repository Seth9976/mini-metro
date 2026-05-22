using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000276 RID: 630
	[Serializable]
	public class QueuedFunctionModel : PlayFabBaseModel
	{
		// Token: 0x04000D72 RID: 3442
		public string ConnectionString;

		// Token: 0x04000D73 RID: 3443
		public string FunctionName;

		// Token: 0x04000D74 RID: 3444
		public string QueueName;
	}
}
