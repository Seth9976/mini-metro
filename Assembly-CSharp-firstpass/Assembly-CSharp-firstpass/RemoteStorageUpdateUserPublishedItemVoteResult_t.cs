using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BD RID: 189
	[CallbackIdentity(1324)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageUpdateUserPublishedItemVoteResult_t
	{
		// Token: 0x04000222 RID: 546
		public const int k_iCallback = 1324;

		// Token: 0x04000223 RID: 547
		public EResult m_eResult;

		// Token: 0x04000224 RID: 548
		public PublishedFileId_t m_nPublishedFileId;
	}
}
