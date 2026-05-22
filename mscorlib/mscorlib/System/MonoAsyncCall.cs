using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001C2 RID: 450
	[StructLayout(0)]
	internal class MonoAsyncCall
	{
		// Token: 0x04000779 RID: 1913
		private object msg;

		// Token: 0x0400077A RID: 1914
		private IntPtr cb_method;

		// Token: 0x0400077B RID: 1915
		private object cb_target;

		// Token: 0x0400077C RID: 1916
		private object state;

		// Token: 0x0400077D RID: 1917
		private object res;

		// Token: 0x0400077E RID: 1918
		private object out_args;
	}
}
