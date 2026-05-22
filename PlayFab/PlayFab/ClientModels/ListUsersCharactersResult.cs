using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200036C RID: 876
	[Serializable]
	public class ListUsersCharactersResult : PlayFabResultCommon
	{
		// Token: 0x040011D2 RID: 4562
		public List<CharacterResult> Characters;
	}
}
