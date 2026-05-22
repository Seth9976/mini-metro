using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200025B RID: 603
	[Serializable]
	public class ExecuteCloudScriptResult : PlayFabResultCommon
	{
		// Token: 0x04000CEB RID: 3307
		public int APIRequestsIssued;

		// Token: 0x04000CEC RID: 3308
		public ScriptExecutionError Error;

		// Token: 0x04000CED RID: 3309
		public double ExecutionTimeSeconds;

		// Token: 0x04000CEE RID: 3310
		public string FunctionName;

		// Token: 0x04000CEF RID: 3311
		public object FunctionResult;

		// Token: 0x04000CF0 RID: 3312
		public bool? FunctionResultTooLarge;

		// Token: 0x04000CF1 RID: 3313
		public int HttpRequestsIssued;

		// Token: 0x04000CF2 RID: 3314
		public List<LogStatement> Logs;

		// Token: 0x04000CF3 RID: 3315
		public bool? LogsTooLarge;

		// Token: 0x04000CF4 RID: 3316
		public uint MemoryConsumedBytes;

		// Token: 0x04000CF5 RID: 3317
		public double ProcessorTimeSeconds;

		// Token: 0x04000CF6 RID: 3318
		public int Revision;
	}
}
