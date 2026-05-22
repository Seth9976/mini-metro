using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000052 RID: 82
	[CallbackIdentity(210)]
	[StructLayout(0, Pack = 8)]
	public struct AssociateWithClanResult_t
	{
		// Token: 0x04000088 RID: 136
		public const int k_iCallback = 210;

		// Token: 0x04000089 RID: 137
		public EResult m_eResult;
	}
}
