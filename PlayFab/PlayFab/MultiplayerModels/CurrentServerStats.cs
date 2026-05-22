using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000099 RID: 153
	[Serializable]
	public class CurrentServerStats : PlayFabBaseModel
	{
		// Token: 0x04000523 RID: 1315
		public int Active;

		// Token: 0x04000524 RID: 1316
		public int Propping;

		// Token: 0x04000525 RID: 1317
		public int StandingBy;

		// Token: 0x04000526 RID: 1318
		public int Total;
	}
}
