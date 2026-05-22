using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CE RID: 206
	[CallbackIdentity(3407)]
	[StructLayout(0, Pack = 8)]
	public struct UserFavoriteItemsListChanged_t
	{
		// Token: 0x04000264 RID: 612
		public const int k_iCallback = 3407;

		// Token: 0x04000265 RID: 613
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000266 RID: 614
		public EResult m_eResult;

		// Token: 0x04000267 RID: 615
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bWasAddRequest;
	}
}
