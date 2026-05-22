using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200016A RID: 362
	[StructLayout(0, Pack = 8)]
	public struct P2PSessionState_t
	{
		// Token: 0x04000A54 RID: 2644
		public byte m_bConnectionActive;

		// Token: 0x04000A55 RID: 2645
		public byte m_bConnecting;

		// Token: 0x04000A56 RID: 2646
		public byte m_eP2PSessionError;

		// Token: 0x04000A57 RID: 2647
		public byte m_bUsingRelay;

		// Token: 0x04000A58 RID: 2648
		public int m_nBytesQueuedForSend;

		// Token: 0x04000A59 RID: 2649
		public int m_nPacketsQueuedForSend;

		// Token: 0x04000A5A RID: 2650
		public uint m_nRemoteIP;

		// Token: 0x04000A5B RID: 2651
		public ushort m_nRemotePort;
	}
}
