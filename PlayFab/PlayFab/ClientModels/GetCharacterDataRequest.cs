using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	public class GetCharacterDataRequest : PlayFabRequestCommon
	{
		// Token: 0x0400109E RID: 4254
		public string CharacterId;

		// Token: 0x0400109F RID: 4255
		public uint? IfChangedFromDataVersion;

		// Token: 0x040010A0 RID: 4256
		public List<string> Keys;

		// Token: 0x040010A1 RID: 4257
		public string PlayFabId;
	}
}
