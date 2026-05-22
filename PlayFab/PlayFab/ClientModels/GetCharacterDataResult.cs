using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	public class GetCharacterDataResult : PlayFabResultCommon
	{
		// Token: 0x040010A2 RID: 4258
		public string CharacterId;

		// Token: 0x040010A3 RID: 4259
		public Dictionary<string, UserDataRecord> Data;

		// Token: 0x040010A4 RID: 4260
		public uint DataVersion;
	}
}
