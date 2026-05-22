using System;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x020000EE RID: 238
	public sealed class SafeProcessHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0000F36C File Offset: 0x0000D56C
		internal SafeProcessHandle(IntPtr handle)
			: base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000F37C File Offset: 0x0000D57C
		public SafeProcessHandle(IntPtr existingHandle, bool ownsHandle)
			: base(ownsHandle)
		{
			base.SetHandle(existingHandle);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000F38C File Offset: 0x0000D58C
		protected override bool ReleaseHandle()
		{
			return NativeMethods.CloseProcess(this.handle);
		}

		// Token: 0x040003D9 RID: 985
		internal static SafeProcessHandle InvalidHandle = new SafeProcessHandle(IntPtr.Zero);
	}
}
