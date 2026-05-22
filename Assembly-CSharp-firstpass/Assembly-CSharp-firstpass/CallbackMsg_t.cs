using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200016F RID: 367
	[StructLayout(0, Pack = 8)]
	public struct CallbackMsg_t
	{
		// Token: 0x04000A7F RID: 2687
		public int m_hSteamUser;

		// Token: 0x04000A80 RID: 2688
		public int m_iCallback;

		// Token: 0x04000A81 RID: 2689
		public IntPtr m_pubParam;

		// Token: 0x04000A82 RID: 2690
		public int m_cubParam;
	}
}
