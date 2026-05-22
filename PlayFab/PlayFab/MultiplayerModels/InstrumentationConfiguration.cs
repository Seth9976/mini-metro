using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D8 RID: 216
	[Serializable]
	public class InstrumentationConfiguration : PlayFabBaseModel
	{
		// Token: 0x040005F9 RID: 1529
		public bool? IsEnabled;

		// Token: 0x040005FA RID: 1530
		public List<string> ProcessesToMonitor;
	}
}
