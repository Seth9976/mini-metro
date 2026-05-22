using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C1 RID: 193
	[CallbackIdentity(1328)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageEnumeratePublishedFilesByUserActionResult_t
	{
		// Token: 0x04000232 RID: 562
		public const int k_iCallback = 1328;

		// Token: 0x04000233 RID: 563
		public EResult m_eResult;

		// Token: 0x04000234 RID: 564
		public EWorkshopFileAction m_eAction;

		// Token: 0x04000235 RID: 565
		public int m_nResultsReturned;

		// Token: 0x04000236 RID: 566
		public int m_nTotalResultCount;

		// Token: 0x04000237 RID: 567
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;

		// Token: 0x04000238 RID: 568
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public uint[] m_rgRTimeUpdated;
	}
}
