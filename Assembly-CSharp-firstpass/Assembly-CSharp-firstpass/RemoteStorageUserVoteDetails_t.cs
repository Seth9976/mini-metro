using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BE RID: 190
	[CallbackIdentity(1325)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageUserVoteDetails_t
	{
		// Token: 0x04000225 RID: 549
		public const int k_iCallback = 1325;

		// Token: 0x04000226 RID: 550
		public EResult m_eResult;

		// Token: 0x04000227 RID: 551
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000228 RID: 552
		public EWorkshopVote m_eVote;
	}
}
