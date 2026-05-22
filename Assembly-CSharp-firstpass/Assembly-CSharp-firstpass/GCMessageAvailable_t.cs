using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000048 RID: 72
	[CallbackIdentity(1701)]
	[StructLayout(0, Pack = 8)]
	public struct GCMessageAvailable_t
	{
		// Token: 0x04000063 RID: 99
		public const int k_iCallback = 1701;

		// Token: 0x04000064 RID: 100
		public uint m_nMessageSize;
	}
}
