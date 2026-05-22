using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AA RID: 170
	[CallbackIdentity(1301)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageAppSyncedClient_t
	{
		// Token: 0x040001BC RID: 444
		public const int k_iCallback = 1301;

		// Token: 0x040001BD RID: 445
		public AppId_t m_nAppID;

		// Token: 0x040001BE RID: 446
		public EResult m_eResult;

		// Token: 0x040001BF RID: 447
		public int m_unNumDownloads;
	}
}
