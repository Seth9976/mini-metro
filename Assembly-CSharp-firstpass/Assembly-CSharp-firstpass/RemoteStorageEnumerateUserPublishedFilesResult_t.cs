using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B1 RID: 177
	[CallbackIdentity(1312)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageEnumerateUserPublishedFilesResult_t
	{
		// Token: 0x040001D8 RID: 472
		public const int k_iCallback = 1312;

		// Token: 0x040001D9 RID: 473
		public EResult m_eResult;

		// Token: 0x040001DA RID: 474
		public int m_nResultsReturned;

		// Token: 0x040001DB RID: 475
		public int m_nTotalResultCount;

		// Token: 0x040001DC RID: 476
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;
	}
}
