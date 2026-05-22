using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CC RID: 204
	[CallbackIdentity(3405)]
	[StructLayout(0, Pack = 8)]
	public struct ItemInstalled_t
	{
		// Token: 0x0400025D RID: 605
		public const int k_iCallback = 3405;

		// Token: 0x0400025E RID: 606
		public AppId_t m_unAppID;

		// Token: 0x0400025F RID: 607
		public PublishedFileId_t m_nPublishedFileId;
	}
}
