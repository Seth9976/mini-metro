using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C5 RID: 197
	[CallbackIdentity(1332)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageFileReadAsyncComplete_t
	{
		// Token: 0x04000242 RID: 578
		public const int k_iCallback = 1332;

		// Token: 0x04000243 RID: 579
		public SteamAPICall_t m_hFileReadAsync;

		// Token: 0x04000244 RID: 580
		public EResult m_eResult;

		// Token: 0x04000245 RID: 581
		public uint m_nOffset;

		// Token: 0x04000246 RID: 582
		public uint m_cubRead;
	}
}
