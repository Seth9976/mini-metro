using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C2 RID: 194
	[CallbackIdentity(1329)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStoragePublishFileProgress_t
	{
		// Token: 0x04000239 RID: 569
		public const int k_iCallback = 1329;

		// Token: 0x0400023A RID: 570
		public double m_dPercentFile;

		// Token: 0x0400023B RID: 571
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPreview;
	}
}
