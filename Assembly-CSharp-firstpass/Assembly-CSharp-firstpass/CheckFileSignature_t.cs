using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F7 RID: 247
	[CallbackIdentity(705)]
	[StructLayout(0, Pack = 8)]
	public struct CheckFileSignature_t
	{
		// Token: 0x040002F4 RID: 756
		public const int k_iCallback = 705;

		// Token: 0x040002F5 RID: 757
		public ECheckFileSignature m_eCheckFileSignature;
	}
}
