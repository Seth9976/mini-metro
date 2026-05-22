using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000117 RID: 279
	[Serializable]
	public class Port : PlayFabBaseModel
	{
		// Token: 0x040006C4 RID: 1732
		public string Name;

		// Token: 0x040006C5 RID: 1733
		public int Num;

		// Token: 0x040006C6 RID: 1734
		public ProtocolType Protocol;
	}
}
