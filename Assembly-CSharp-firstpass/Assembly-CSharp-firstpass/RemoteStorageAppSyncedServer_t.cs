using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AB RID: 171
	[CallbackIdentity(1302)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageAppSyncedServer_t
	{
		// Token: 0x040001C0 RID: 448
		public const int k_iCallback = 1302;

		// Token: 0x040001C1 RID: 449
		public AppId_t m_nAppID;

		// Token: 0x040001C2 RID: 450
		public EResult m_eResult;

		// Token: 0x040001C3 RID: 451
		public int m_unNumUploads;
	}
}
