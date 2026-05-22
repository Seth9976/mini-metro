using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B8 RID: 184
	[CallbackIdentity(1319)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageEnumerateWorkshopFilesResult_t
	{
		// Token: 0x0400020A RID: 522
		public const int k_iCallback = 1319;

		// Token: 0x0400020B RID: 523
		public EResult m_eResult;

		// Token: 0x0400020C RID: 524
		public int m_nResultsReturned;

		// Token: 0x0400020D RID: 525
		public int m_nTotalResultCount;

		// Token: 0x0400020E RID: 526
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;

		// Token: 0x0400020F RID: 527
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public float[] m_rgScore;

		// Token: 0x04000210 RID: 528
		public AppId_t m_nAppId;

		// Token: 0x04000211 RID: 529
		public uint m_unStartIndex;
	}
}
