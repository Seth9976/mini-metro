using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D6 RID: 726
	[Serializable]
	public class ExecuteCloudScriptResult : PlayFabResultCommon
	{
		// Token: 0x0400104C RID: 4172
		public int APIRequestsIssued;

		// Token: 0x0400104D RID: 4173
		public ScriptExecutionError Error;

		// Token: 0x0400104E RID: 4174
		public double ExecutionTimeSeconds;

		// Token: 0x0400104F RID: 4175
		public string FunctionName;

		// Token: 0x04001050 RID: 4176
		public object FunctionResult;

		// Token: 0x04001051 RID: 4177
		public bool? FunctionResultTooLarge;

		// Token: 0x04001052 RID: 4178
		public int HttpRequestsIssued;

		// Token: 0x04001053 RID: 4179
		public List<LogStatement> Logs;

		// Token: 0x04001054 RID: 4180
		public bool? LogsTooLarge;

		// Token: 0x04001055 RID: 4181
		public uint MemoryConsumedBytes;

		// Token: 0x04001056 RID: 4182
		public double ProcessorTimeSeconds;

		// Token: 0x04001057 RID: 4183
		public int Revision;
	}
}
