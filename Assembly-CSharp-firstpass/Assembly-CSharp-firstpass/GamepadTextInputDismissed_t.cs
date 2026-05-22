using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F8 RID: 248
	[CallbackIdentity(714)]
	[StructLayout(0, Pack = 8)]
	public struct GamepadTextInputDismissed_t
	{
		// Token: 0x040002F6 RID: 758
		public const int k_iCallback = 714;

		// Token: 0x040002F7 RID: 759
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSubmitted;

		// Token: 0x040002F8 RID: 760
		public uint m_unSubmittedText;
	}
}
