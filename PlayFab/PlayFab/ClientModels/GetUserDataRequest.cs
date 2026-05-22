using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000340 RID: 832
	[Serializable]
	public class GetUserDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04001165 RID: 4453
		public uint? IfChangedFromDataVersion;

		// Token: 0x04001166 RID: 4454
		public List<string> Keys;

		// Token: 0x04001167 RID: 4455
		public string PlayFabId;
	}
}
