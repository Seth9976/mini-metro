using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C3 RID: 707
	[Serializable]
	public class ConsumePSNEntitlementsResult : PlayFabResultCommon
	{
		// Token: 0x04000E84 RID: 3716
		public List<ItemInstance> ItemsGranted;
	}
}
