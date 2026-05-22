using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E0 RID: 224
	[CallbackIdentity(152)]
	[StructLayout(0, Pack = 8)]
	public struct MicroTxnAuthorizationResponse_t
	{
		// Token: 0x040002A2 RID: 674
		public const int k_iCallback = 152;

		// Token: 0x040002A3 RID: 675
		public uint m_unAppID;

		// Token: 0x040002A4 RID: 676
		public ulong m_ulOrderID;

		// Token: 0x040002A5 RID: 677
		public byte m_bAuthorized;
	}
}
