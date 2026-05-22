using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C3 RID: 195
	[CallbackIdentity(1330)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishedFileUpdated_t
	{
		// Token: 0x0400023C RID: 572
		public const int k_iCallback = 1330;

		// Token: 0x0400023D RID: 573
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400023E RID: 574
		public AppId_t m_nAppID;

		// Token: 0x0400023F RID: 575
		public ulong m_ulUnused;
	}
}
