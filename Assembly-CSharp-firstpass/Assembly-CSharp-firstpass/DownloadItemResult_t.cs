using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CD RID: 205
	[CallbackIdentity(3406)]
	[StructLayout(0, Pack = 8)]
	public struct DownloadItemResult_t
	{
		// Token: 0x04000260 RID: 608
		public const int k_iCallback = 3406;

		// Token: 0x04000261 RID: 609
		public AppId_t m_unAppID;

		// Token: 0x04000262 RID: 610
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000263 RID: 611
		public EResult m_eResult;
	}
}
