using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B5 RID: 693
	[Serializable]
	public class CharacterInventory : PlayFabBaseModel
	{
		// Token: 0x04000E5C RID: 3676
		public string CharacterId;

		// Token: 0x04000E5D RID: 3677
		public List<ItemInstance> Inventory;
	}
}
