using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public class WindowsCrashDumpConfiguration : PlayFabBaseModel
	{
		// Token: 0x04000777 RID: 1911
		public int? CustomDumpFlags;

		// Token: 0x04000778 RID: 1912
		public int? DumpType;

		// Token: 0x04000779 RID: 1913
		public bool IsEnabled;
	}
}
