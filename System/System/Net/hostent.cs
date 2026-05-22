using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x0200047F RID: 1151
	[StructLayout(0, CharSet = CharSet.Unicode)]
	internal struct hostent
	{
		// Token: 0x040012B6 RID: 4790
		public IntPtr h_name;

		// Token: 0x040012B7 RID: 4791
		public IntPtr h_aliases;

		// Token: 0x040012B8 RID: 4792
		public short h_addrtype;

		// Token: 0x040012B9 RID: 4793
		public short h_length;

		// Token: 0x040012BA RID: 4794
		public IntPtr h_addr_list;
	}
}
