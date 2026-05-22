using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BF RID: 191
	[CallbackIdentity(1326)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageEnumerateUserSharedWorkshopFilesResult_t
	{
		// Token: 0x04000229 RID: 553
		public const int k_iCallback = 1326;

		// Token: 0x0400022A RID: 554
		public EResult m_eResult;

		// Token: 0x0400022B RID: 555
		public int m_nResultsReturned;

		// Token: 0x0400022C RID: 556
		public int m_nTotalResultCount;

		// Token: 0x0400022D RID: 557
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;
	}
}
