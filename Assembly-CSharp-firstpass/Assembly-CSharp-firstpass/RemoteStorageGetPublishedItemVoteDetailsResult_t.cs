using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B9 RID: 185
	[CallbackIdentity(1320)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageGetPublishedItemVoteDetailsResult_t
	{
		// Token: 0x04000212 RID: 530
		public const int k_iCallback = 1320;

		// Token: 0x04000213 RID: 531
		public EResult m_eResult;

		// Token: 0x04000214 RID: 532
		public PublishedFileId_t m_unPublishedFileId;

		// Token: 0x04000215 RID: 533
		public int m_nVotesFor;

		// Token: 0x04000216 RID: 534
		public int m_nVotesAgainst;

		// Token: 0x04000217 RID: 535
		public int m_nReports;

		// Token: 0x04000218 RID: 536
		public float m_fScore;
	}
}
