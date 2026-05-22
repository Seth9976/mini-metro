using System;

namespace PlayFab.SharedModels
{
	// Token: 0x02000039 RID: 57
	public class PlayFabResult<TResult> where TResult : PlayFabResultCommon
	{
		// Token: 0x04000346 RID: 838
		public TResult Result;

		// Token: 0x04000347 RID: 839
		public object CustomData;
	}
}
