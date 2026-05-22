using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001FD RID: 509
	[Serializable]
	public class InventoryItemReference : PlayFabBaseModel
	{
		// Token: 0x04000ABC RID: 2748
		public AlternateId AlternateId;

		// Token: 0x04000ABD RID: 2749
		public string Id;

		// Token: 0x04000ABE RID: 2750
		public string StackId;
	}
}
