using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000089 RID: 137
	internal sealed class SafePasswordHandle : SafeHandle
	{
		// Token: 0x060002AD RID: 685 RVA: 0x0001105D File Offset: 0x0000F25D
		private IntPtr CreateHandle(string password)
		{
			return Marshal.StringToHGlobalUni(password);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00011065 File Offset: 0x0000F265
		private void FreeHandle()
		{
			Marshal.ZeroFreeGlobalAllocUnicode(this.handle);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00011072 File Offset: 0x0000F272
		public SafePasswordHandle(string password)
			: base(IntPtr.Zero, true)
		{
			if (password != null)
			{
				base.SetHandle(this.CreateHandle(password));
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00011090 File Offset: 0x0000F290
		protected override bool ReleaseHandle()
		{
			if (this.handle != IntPtr.Zero)
			{
				this.FreeHandle();
			}
			base.SetHandle((IntPtr)(-1));
			return true;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000110B7 File Offset: 0x0000F2B7
		protected override void Dispose(bool disposing)
		{
			if (disposing && SafeHandleCache<SafePasswordHandle>.IsCachedInvalidHandle(this))
			{
				return;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x000110CC File Offset: 0x0000F2CC
		public override bool IsInvalid
		{
			get
			{
				return this.handle == (IntPtr)(-1);
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000110DF File Offset: 0x0000F2DF
		internal string Mono_DangerousGetString()
		{
			return Marshal.PtrToStringUni(base.DangerousGetHandle());
		}
	}
}
