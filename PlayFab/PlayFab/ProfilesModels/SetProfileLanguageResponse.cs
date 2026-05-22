using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class SetProfileLanguageResponse : PlayFabResultCommon
	{
		// Token: 0x040003C2 RID: 962
		public OperationTypes? OperationResult;

		// Token: 0x040003C3 RID: 963
		public int? VersionNumber;
	}
}
