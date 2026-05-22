using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003B9 RID: 953
	internal struct kevent : IDisposable
	{
		// Token: 0x06001857 RID: 6231 RVA: 0x0006229A File Offset: 0x0006049A
		public void Dispose()
		{
			if (this.udata != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.udata);
			}
		}

		// Token: 0x04000DE9 RID: 3561
		public UIntPtr ident;

		// Token: 0x04000DEA RID: 3562
		public EventFilter filter;

		// Token: 0x04000DEB RID: 3563
		public EventFlags flags;

		// Token: 0x04000DEC RID: 3564
		public FilterFlags fflags;

		// Token: 0x04000DED RID: 3565
		public IntPtr data;

		// Token: 0x04000DEE RID: 3566
		public IntPtr udata;
	}
}
