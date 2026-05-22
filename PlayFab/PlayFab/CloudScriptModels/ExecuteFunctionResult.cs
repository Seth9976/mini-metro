using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200025E RID: 606
	[Serializable]
	public class ExecuteFunctionResult : PlayFabResultCommon
	{
		// Token: 0x04000D03 RID: 3331
		public FunctionExecutionError Error;

		// Token: 0x04000D04 RID: 3332
		public int ExecutionTimeMilliseconds;

		// Token: 0x04000D05 RID: 3333
		public string FunctionName;

		// Token: 0x04000D06 RID: 3334
		public object FunctionResult;

		// Token: 0x04000D07 RID: 3335
		public bool? FunctionResultTooLarge;
	}
}
