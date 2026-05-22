using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D6 RID: 214
	[CallbackIdentity(3415)]
	[StructLayout(0, Pack = 8)]
	public struct RemoveAppDependencyResult_t
	{
		// Token: 0x04000282 RID: 642
		public const int k_iCallback = 3415;

		// Token: 0x04000283 RID: 643
		public EResult m_eResult;

		// Token: 0x04000284 RID: 644
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000285 RID: 645
		public AppId_t m_nAppID;
	}
}
