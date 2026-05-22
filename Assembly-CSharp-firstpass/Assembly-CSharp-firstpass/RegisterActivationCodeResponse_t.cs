using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002F RID: 47
	[CallbackIdentity(1008)]
	[StructLayout(0, Pack = 8)]
	public struct RegisterActivationCodeResponse_t
	{
		// Token: 0x0400000E RID: 14
		public const int k_iCallback = 1008;

		// Token: 0x0400000F RID: 15
		public ERegisterActivationCodeResult m_eResult;

		// Token: 0x04000010 RID: 16
		public uint m_unPackageRegistered;
	}
}
