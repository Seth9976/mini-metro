using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000DC RID: 220
	[CallbackIdentity(113)]
	[StructLayout(0, Pack = 8)]
	public struct ClientGameServerDeny_t
	{
		// Token: 0x04000295 RID: 661
		public const int k_iCallback = 113;

		// Token: 0x04000296 RID: 662
		public uint m_uAppID;

		// Token: 0x04000297 RID: 663
		public uint m_unGameServerIP;

		// Token: 0x04000298 RID: 664
		public ushort m_usGameServerPort;

		// Token: 0x04000299 RID: 665
		public ushort m_bSecure;

		// Token: 0x0400029A RID: 666
		public uint m_uReason;
	}
}
