using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D5 RID: 213
	[CallbackIdentity(3414)]
	[StructLayout(0, Pack = 8)]
	public struct AddAppDependencyResult_t
	{
		// Token: 0x0400027E RID: 638
		public const int k_iCallback = 3414;

		// Token: 0x0400027F RID: 639
		public EResult m_eResult;

		// Token: 0x04000280 RID: 640
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000281 RID: 641
		public AppId_t m_nAppID;
	}
}
