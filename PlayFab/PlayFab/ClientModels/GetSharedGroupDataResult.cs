using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000333 RID: 819
	[Serializable]
	public class GetSharedGroupDataResult : PlayFabResultCommon
	{
		// Token: 0x04001150 RID: 4432
		public Dictionary<string, SharedGroupDataRecord> Data;

		// Token: 0x04001151 RID: 4433
		public List<string> Members;
	}
}
