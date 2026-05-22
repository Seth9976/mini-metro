using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public class TitleMultiplayerServersQuotas : PlayFabBaseModel
	{
		// Token: 0x04000748 RID: 1864
		public List<CoreCapacity> CoreCapacities;
	}
}
