using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000ED RID: 237
	[Serializable]
	public class ListCertificateSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x04000637 RID: 1591
		public List<CertificateSummary> CertificateSummaries;

		// Token: 0x04000638 RID: 1592
		public int PageSize;

		// Token: 0x04000639 RID: 1593
		public string SkipToken;
	}
}
