using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AD RID: 173
	[CallbackIdentity(1305)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageAppSyncStatusCheck_t
	{
		// Token: 0x040001CA RID: 458
		public const int k_iCallback = 1305;

		// Token: 0x040001CB RID: 459
		public AppId_t m_nAppID;

		// Token: 0x040001CC RID: 460
		public EResult m_eResult;
	}
}
