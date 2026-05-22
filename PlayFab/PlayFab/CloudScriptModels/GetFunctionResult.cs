using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000262 RID: 610
	[Serializable]
	public class GetFunctionResult : PlayFabResultCommon
	{
		// Token: 0x04000D10 RID: 3344
		public string ConnectionString;

		// Token: 0x04000D11 RID: 3345
		public string FunctionUrl;

		// Token: 0x04000D12 RID: 3346
		public string QueueName;

		// Token: 0x04000D13 RID: 3347
		public string TriggerType;
	}
}
