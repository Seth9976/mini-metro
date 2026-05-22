using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000347 RID: 839
	[Serializable]
	public class GrantCharacterToUserResult : PlayFabResultCommon
	{
		// Token: 0x04001176 RID: 4470
		public string CharacterId;

		// Token: 0x04001177 RID: 4471
		public string CharacterType;

		// Token: 0x04001178 RID: 4472
		public bool Result;
	}
}
