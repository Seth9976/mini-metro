using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D4 RID: 212
	[CallbackIdentity(3413)]
	[StructLayout(0, Pack = 8)]
	public struct RemoveUGCDependencyResult_t
	{
		// Token: 0x0400027A RID: 634
		public const int k_iCallback = 3413;

		// Token: 0x0400027B RID: 635
		public EResult m_eResult;

		// Token: 0x0400027C RID: 636
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x0400027D RID: 637
		public PublishedFileId_t m_nChildPublishedFileId;
	}
}
