using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000324 RID: 804
	[Serializable]
	public class GetPlayFabIDsFromNintendoSwitchDeviceIdsResult : PlayFabResultCommon
	{
		// Token: 0x04001137 RID: 4407
		public List<NintendoSwitchPlayFabIdPair> Data;
	}
}
