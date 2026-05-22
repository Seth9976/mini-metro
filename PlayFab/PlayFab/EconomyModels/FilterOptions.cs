using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D9 RID: 473
	[Serializable]
	public class FilterOptions : PlayFabBaseModel
	{
		// Token: 0x04000A56 RID: 2646
		public string Filter;

		// Token: 0x04000A57 RID: 2647
		public bool? IncludeAllItems;
	}
}
