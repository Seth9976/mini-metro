using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x0200008A RID: 138
	internal class SafeThreadPoolIOHandle : SafeHandle
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x000110EC File Offset: 0x0000F2EC
		static SafeThreadPoolIOHandle()
		{
			if (!Environment.IsRunningOnWindows)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000110FB File Offset: 0x0000F2FB
		private SafeThreadPoolIOHandle()
			: base(IntPtr.Zero, true)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00011109 File Offset: 0x0000F309
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0001111B File Offset: 0x0000F31B
		protected override bool ReleaseHandle()
		{
			Interop.mincore.CloseThreadpoolIo(this.handle);
			return true;
		}
	}
}
