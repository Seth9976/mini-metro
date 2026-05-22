using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000033 RID: 51
	[CallbackIdentity(1030)]
	[StructLayout(0, Pack = 8)]
	public struct TimedTrialStatus_t
	{
		// Token: 0x0400001C RID: 28
		public const int k_iCallback = 1030;

		// Token: 0x0400001D RID: 29
		public AppId_t m_unAppID;

		// Token: 0x0400001E RID: 30
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bIsOffline;

		// Token: 0x0400001F RID: 31
		public uint m_unSecondsAllowed;

		// Token: 0x04000020 RID: 32
		public uint m_unSecondsPlayed;
	}
}
