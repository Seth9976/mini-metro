using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000341 RID: 833
	[Serializable]
	public class GetUserDataResult : PlayFabResultCommon
	{
		// Token: 0x04001168 RID: 4456
		public Dictionary<string, UserDataRecord> Data;

		// Token: 0x04001169 RID: 4457
		public uint DataVersion;
	}
}
